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
using NFCom.Classes.Flags;
using NFCom.Classes.Informacoes;
using NFCom.Utils.QrCode;
using NFComDocumento = NFCom.Classes.NFCom;

namespace NFCom.Utils.Extensoes
{
    /// <summary>
    /// Extensões da NFCom: serialização, chave de acesso, assinatura digital e QR Code.
    /// </summary>
    /// <remarks>
    /// Nenhuma extensão calcula valores fiscais. A chave de acesso e o dígito verificador seguem o MOC da NFCom,
    /// Visão Geral §2.1.3; a assinatura segue o §5 (XMLDSig enveloped, RSA-SHA1, C14N, referência ao Id de infNFCom);
    /// o QR Code segue o §9.
    /// </remarks>
    public static class ExtNFCom
    {
        /// <summary>Prefixo do atributo Id de infNFCom ("NFCom" + chave).</summary>
        public const string PrefixoId = "NFCom";

        /// <summary>
        /// Serializa a NFCom em XML (sem declaração, sem formatação, sem os atributos xsi/xsd).
        /// </summary>
        /// <param name="nfcom">NFCom.</param>
        /// <returns>O XML da NFCom.</returns>
        public static string ObterXmlString(this NFComDocumento nfcom)
        {
            if (nfcom == null) throw new ArgumentNullException(nameof(nfcom));
            return FuncoesXml.ClasseParaXmlString(nfcom);
        }

        /// <summary>
        /// Desserializa o XML de uma NFCom (elemento raiz <c>NFCom</c>).
        /// </summary>
        /// <param name="xml">XML da NFCom.</param>
        /// <returns>A NFCom.</returns>
        public static NFComDocumento CarregarDeXmlString(string xml)
        {
            if (string.IsNullOrWhiteSpace(xml)) throw new ArgumentException("O XML da NFCom não foi informado.", nameof(xml));
            return FuncoesXml.XmlStringParaClasse<NFComDocumento>(xml);
        }

        /// <summary>
        /// Devolve a chave de acesso (44 posições) a partir do atributo Id de infNFCom, sem o prefixo "NFCom".
        /// </summary>
        /// <param name="nfcom">NFCom.</param>
        /// <returns>A chave, ou <c>null</c> quando o Id ainda não foi gerado.</returns>
        public static string ObterChave(this NFComDocumento nfcom)
        {
            var id = nfcom != null && nfcom.infNFCom != null ? nfcom.infNFCom.Id : null;
            if (string.IsNullOrEmpty(id)) return null;
            return id.StartsWith(PrefixoId, StringComparison.Ordinal) ? id.Substring(PrefixoId.Length) : id;
        }

        /// <summary>
        /// Gera a chave de acesso a partir dos campos de ide e emit, preenche <c>ide/cDV</c> e o atributo
        /// <c>infNFCom/@Id</c> ("NFCom" + chave).
        /// </summary>
        /// <remarks>
        /// Campos usados (MOC VG §2.1.3): cUF, AAMM de dhEmi, emit/CNPJ, mod (62), serie, nNF, tpEmis, nSiteAutoriz
        /// e cNF (7 dígitos, informado pelo emitente). O cDV é o módulo 11 da chave.
        /// </remarks>
        /// <param name="nfcom">NFCom com ide e emit preenchidos.</param>
        /// <returns>A chave de acesso gerada.</returns>
        public static string GerarChave(this NFComDocumento nfcom)
        {
            if (nfcom == null || nfcom.infNFCom == null || nfcom.infNFCom.ide == null || nfcom.infNFCom.emit == null)
                throw new InvalidOperationException("A NFCom precisa dos grupos infNFCom/ide e infNFCom/emit para gerar a chave de acesso.");

            var ide = nfcom.infNFCom.ide;
            int codigoNumerico;
            if (string.IsNullOrWhiteSpace(ide.cNF) || ide.cNF.Length != 7 || !int.TryParse(ide.cNF, NumberStyles.None, CultureInfo.InvariantCulture, out codigoNumerico))
                throw new InvalidOperationException("O campo ide/cNF deve ter 7 dígitos numéricos.");

            var dados = ChaveFiscal.ObterChaveComSiteAutorizador(ide.cUF, ide.dhEmi, nfcom.infNFCom.emit.CNPJ, ide.mod,
                ide.serie, ide.nNF, (int)ide.tpEmis, ide.nSiteAutoriz, codigoNumerico);

            ide.cDV = dados.DigitoVerificador;
            nfcom.infNFCom.Id = PrefixoId + dados.Chave;
            return dados.Chave;
        }

        /// <summary>
        /// Assina o grupo infNFCom e preenche <c>Signature</c>.
        /// </summary>
        /// <param name="nfcom">NFCom com o Id de infNFCom já gerado (ver <see cref="GerarChave"/>).</param>
        /// <param name="certificado">Certificado digital do emitente, com chave privada.</param>
        public static void Assinar(this NFComDocumento nfcom, X509Certificate2 certificado)
        {
            if (nfcom == null || nfcom.infNFCom == null) throw new ArgumentNullException(nameof(nfcom));
            if (certificado == null) throw new ArgumentNullException(nameof(certificado));
            if (string.IsNullOrEmpty(nfcom.infNFCom.Id)) throw new InvalidOperationException("Gere a chave de acesso (infNFCom/@Id) antes de assinar a NFCom.");

            nfcom.Signature = null;
            nfcom.Signature = AssinaturaDigital.Assina(nfcom, nfcom.infNFCom.Id, certificado);
        }

        /// <summary>
        /// Preenche <c>infNFComSupl/qrCodNFCom</c>. Em contingência off-line (tpEmis = 2) inclui o parâmetro
        /// <c>sign</c> (MOC VG §9.2.2).
        /// </summary>
        /// <param name="nfcom">NFCom com o Id de infNFCom já gerado.</param>
        /// <param name="urlQrCode">URL do QR Code da UF/ambiente (ver <see cref="Enderecos.EnderecadorNFCom"/>).</param>
        /// <param name="certificado">Certificado que assina a NFCom; obrigatório somente em contingência.</param>
        /// <returns>O conteúdo do QR Code.</returns>
        public static string AdicionarQrCode(this NFComDocumento nfcom, string urlQrCode, X509Certificate2 certificado)
        {
            var chave = nfcom.ObterChave();
            if (chave == null) throw new InvalidOperationException("Gere a chave de acesso (infNFCom/@Id) antes de montar o QR Code.");

            var ide = nfcom.infNFCom.ide;
            var conteudo = ide.tpEmis == TipoEmissaoNFCom.Contingencia
                ? QrCodeNFCom.MontarContingencia(urlQrCode, chave, ide.tpAmb, certificado)
                : QrCodeNFCom.Montar(urlQrCode, chave, ide.tpAmb);

            if (nfcom.infNFComSupl == null) nfcom.infNFComSupl = new InfNFComSupl();
            nfcom.infNFComSupl.qrCodNFCom = conteudo;
            return conteudo;
        }
    }
}
