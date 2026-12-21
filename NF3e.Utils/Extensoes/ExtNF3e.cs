/********************************************************************************/
/* Projeto: Biblioteca ZeusNFe                                                  */
/* Biblioteca C# para emissão de Nota Fiscal Eletrônica - NFe e Nota Fiscal de  */
/* Consumidor Eletrônica - NFC-e (http://www.nfe.fazenda.gov.br)                */
/*                                                                              */
/* Direitos Autorais Reservados (c) 2014 Adenilton Batista da Silva             */
/*                                       Zeusdev Tecnologia LTDA ME             */
/*                                                                              */
/*  Você pode obter a última versão desse arquivo no GitHub                     */
/* localizado em https://github.com/adeniltonbs/Zeus.Net.NFe.NFCe               */
/*                                                                              */
/*                                                                              */
/*  Esta biblioteca é software livre; você pode redistribuí-la e/ou modificá-la */
/* sob os termos da Licença Pública Geral Menor do GNU conforme publicada pela  */
/* Free Software Foundation; tanto a versão 2.1 da Licença, ou (a seu critério) */
/* qualquer versão posterior.                                                   */
/*                                                                              */
/*  Esta biblioteca é distribuída na expectativa de que seja útil, porém, SEM   */
/* NENHUMA GARANTIA; nem mesmo a garantia implícita de COMERCIABILIDADE OU      */
/* ADEQUAÇÃO A UMA FINALIDADE ESPECÍFICA. Consulte a Licença Pública Geral Menor*/
/* do GNU para mais detalhes. (Arquivo LICENÇA.TXT ou LICENSE.TXT)              */
/*                                                                              */
/*  Você deve ter recebido uma cópia da Licença Pública Geral Menor do GNU junto*/
/* com esta biblioteca; se não, escreva para a Free Software Foundation, Inc.,  */
/* no endereço 59 Temple Street, Suite 330, Boston, MA 02111-1307 USA.          */
/* Você também pode obter uma copia da licença em:                              */
/* http://www.opensource.org/licenses/lgpl-license.php                          */
/*                                                                              */
/* Zeusdev Tecnologia LTDA ME - adenilton@zeusautomacao.com.br                  */
/* http://www.zeusautomacao.com.br/                                             */
/* Rua Comendador Francisco josé da Cunha, 111 - Itabaiana - SE - 49500-000     */
/********************************************************************************/
using System;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using DFe.Classes.Flags;
using DFe.Utils;
using DFe.Utils.Assinatura;
using NF3e.Classes.Flags;
using NF3e.Classes.Informacoes;
using NF3e.Utils.QrCode;
using NF3eDocumento = NF3e.Classes.NF3e;

namespace NF3e.Utils.Extensoes
{
    /// <summary>
    /// Extensões da NF3e: serialização, chave de acesso, assinatura digital e QR Code.
    /// </summary>
    /// <remarks>
    /// Nenhuma extensão calcula valores fiscais. A chave de acesso e o dígito verificador seguem o MOC da NF3e,
    /// Visão Geral §2.1.3; a assinatura segue o §3.2.4 (XMLDSig enveloped, RSA-SHA1, C14N, referência ao Id de infNF3e);
    /// o QR Code segue o §9.
    /// </remarks>
    public static class ExtNF3e
    {
        /// <summary>Prefixo do atributo Id de infNF3e ("NF3e" + chave).</summary>
        public const string PrefixoId = "NF3e";

        /// <summary>
        /// Serializa a NF3e em XML (sem declaração, sem formatação, sem os atributos xsi/xsd).
        /// </summary>
        /// <param name="nf3e">NF3e.</param>
        /// <returns>O XML da NF3e.</returns>
        public static string ObterXmlString(this NF3eDocumento nf3e)
        {
            if (nf3e == null) throw new ArgumentNullException(nameof(nf3e));
            return FuncoesXml.ClasseParaXmlString(nf3e);
        }

        /// <summary>
        /// Desserializa o XML de uma NF3e (elemento raiz <c>NF3e</c>).
        /// </summary>
        /// <param name="xml">XML da NF3e.</param>
        /// <returns>A NF3e.</returns>
        public static NF3eDocumento CarregarDeXmlString(string xml)
        {
            if (string.IsNullOrWhiteSpace(xml)) throw new ArgumentException("O XML da NF3e não foi informado.", nameof(xml));
            return FuncoesXml.XmlStringParaClasse<NF3eDocumento>(xml);
        }

        /// <summary>
        /// Devolve a chave de acesso (44 posições) a partir do atributo Id de infNF3e, sem o prefixo "NF3e".
        /// </summary>
        /// <param name="nf3e">NF3e.</param>
        /// <returns>A chave, ou <c>null</c> quando o Id ainda não foi gerado.</returns>
        public static string ObterChave(this NF3eDocumento nf3e)
        {
            var id = nf3e != null && nf3e.infNF3e != null ? nf3e.infNF3e.Id : null;
            if (string.IsNullOrEmpty(id)) return null;
            return id.StartsWith(PrefixoId, StringComparison.Ordinal) ? id.Substring(PrefixoId.Length) : id;
        }

        /// <summary>
        /// Gera a chave de acesso a partir dos campos de ide e emit, preenche <c>ide/cDV</c> e o atributo
        /// <c>infNF3e/@Id</c> ("NF3e" + chave).
        /// </summary>
        /// <remarks>
        /// Campos usados (MOC VG §2.1.3): cUF, AAMM de dhEmi, emit/CNPJ, mod (66), serie, nNF, tpEmis, nSiteAutoriz
        /// e cNF (7 dígitos, informado pelo emitente). O cDV é o módulo 11 da chave.
        /// </remarks>
        /// <param name="nf3e">NF3e com ide e emit preenchidos.</param>
        /// <returns>A chave de acesso gerada.</returns>
        public static string GerarChave(this NF3eDocumento nf3e)
        {
            if (nf3e == null || nf3e.infNF3e == null || nf3e.infNF3e.ide == null || nf3e.infNF3e.emit == null)
                throw new InvalidOperationException("A NF3e precisa dos grupos infNF3e/ide e infNF3e/emit para gerar a chave de acesso.");

            var ide = nf3e.infNF3e.ide;
            int codigoNumerico;
            if (string.IsNullOrWhiteSpace(ide.cNF) || ide.cNF.Length != 7 || !int.TryParse(ide.cNF, NumberStyles.None, CultureInfo.InvariantCulture, out codigoNumerico))
                throw new InvalidOperationException("O campo ide/cNF deve ter 7 dígitos numéricos.");

            var dados = ChaveFiscal.ObterChaveComSiteAutorizador(ide.cUF, ide.dhEmi, nf3e.infNF3e.emit.CNPJ, ide.mod,
                ide.serie, ide.nNF, (int)ide.tpEmis, ide.nSiteAutoriz, codigoNumerico);

            ide.cDV = dados.DigitoVerificador;
            nf3e.infNF3e.Id = PrefixoId + dados.Chave;
            return dados.Chave;
        }

        /// <summary>
        /// Assina o grupo infNF3e e preenche <c>Signature</c>.
        /// </summary>
        /// <param name="nf3e">NF3e com o Id de infNF3e já gerado (ver <see cref="GerarChave"/>).</param>
        /// <param name="certificado">Certificado digital do emitente, com chave privada.</param>
        public static void Assinar(this NF3eDocumento nf3e, X509Certificate2 certificado)
        {
            if (nf3e == null || nf3e.infNF3e == null) throw new ArgumentNullException(nameof(nf3e));
            if (certificado == null) throw new ArgumentNullException(nameof(certificado));
            if (string.IsNullOrEmpty(nf3e.infNF3e.Id)) throw new InvalidOperationException("Gere a chave de acesso (infNF3e/@Id) antes de assinar a NF3e.");

            nf3e.Signature = null;
            nf3e.Signature = AssinaturaDigital.Assina(nf3e, nf3e.infNF3e.Id, certificado);
        }

        /// <summary>
        /// Preenche <c>infNF3eSupl/qrCodNF3e</c>. Em contingência off-line (tpEmis = 2) inclui o parâmetro
        /// <c>sign</c> (MOC VG §9.2.2).
        /// </summary>
        /// <param name="nf3e">NF3e com o Id de infNF3e já gerado.</param>
        /// <param name="urlQrCode">URL do QR Code da UF/ambiente (ver <see cref="Enderecos.EnderecadorNF3e"/>).</param>
        /// <param name="certificado">Certificado que assina a NF3e; obrigatório somente em contingência.</param>
        /// <returns>O conteúdo do QR Code.</returns>
        public static string AdicionarQrCode(this NF3eDocumento nf3e, string urlQrCode, X509Certificate2 certificado)
        {
            var chave = nf3e.ObterChave();
            if (chave == null) throw new InvalidOperationException("Gere a chave de acesso (infNF3e/@Id) antes de montar o QR Code.");

            var ide = nf3e.infNF3e.ide;
            var conteudo = ide.tpEmis == TipoEmissaoNF3e.ContingenciaOffLine
                ? QrCodeNF3e.MontarContingencia(urlQrCode, chave, ide.tpAmb, certificado)
                : QrCodeNF3e.Montar(urlQrCode, chave, ide.tpAmb);

            if (nf3e.infNF3eSupl == null) nf3e.infNF3eSupl = new InfNF3eSupl();
            nf3e.infNF3eSupl.qrCodNF3e = conteudo;
            return conteudo;
        }
    }
}
