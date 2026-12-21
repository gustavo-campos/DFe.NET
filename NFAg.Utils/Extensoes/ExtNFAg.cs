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
using NFAg.Classes.Flags;
using NFAg.Classes.Informacoes;
using NFAg.Utils.QrCode;
using NFAgDocumento = NFAg.Classes.NFAg;

namespace NFAg.Utils.Extensoes
{
    /// <summary>
    /// Extensões da NFAg: serialização, chave de acesso, assinatura digital e QR Code.
    /// </summary>
    /// <remarks>
    /// Nenhuma extensão calcula valores fiscais. A chave de acesso e o dígito verificador seguem o MOC da NFAg,
    /// Visão Geral §2.1.3; a assinatura segue o §3.2.4 (XMLDSig enveloped, RSA-SHA1, C14N, referência ao Id de infNFAg);
    /// o QR Code segue o §9.2.
    /// </remarks>
    public static class ExtNFAg
    {
        /// <summary>
        /// Prefixo do atributo Id de infNFAg ("NFAG" + chave). O XSD (tipo TInfNFAg/@Id, padrão
        /// <c>NFAG[0-9]{6}[A-Z0-9]{12}[0-9]{26}</c>) exige "NFAG" em maiúsculas, embora o MOC (Anexo I, campo #002) grafe "NFAg";
        /// prevalece o XSD, que é o que o autorizador valida.
        /// </summary>
        public const string PrefixoId = "NFAG";

        /// <summary>
        /// Serializa a NFAg em XML (sem declaração, sem formatação, sem os atributos xsi/xsd).
        /// </summary>
        /// <param name="nfag">NFAg.</param>
        /// <returns>O XML da NFAg.</returns>
        public static string ObterXmlString(this NFAgDocumento nfag)
        {
            if (nfag == null) throw new ArgumentNullException(nameof(nfag));
            return FuncoesXml.ClasseParaXmlString(nfag);
        }

        /// <summary>
        /// Desserializa o XML de uma NFAg (elemento raiz <c>NFAg</c>).
        /// </summary>
        /// <param name="xml">XML da NFAg.</param>
        /// <returns>A NFAg.</returns>
        public static NFAgDocumento CarregarDeXmlString(string xml)
        {
            if (string.IsNullOrWhiteSpace(xml)) throw new ArgumentException("O XML da NFAg não foi informado.", nameof(xml));
            return FuncoesXml.XmlStringParaClasse<NFAgDocumento>(xml);
        }

        /// <summary>
        /// Devolve a chave de acesso (44 posições) a partir do atributo Id de infNFAg, sem o prefixo "NFAG".
        /// </summary>
        /// <param name="nfag">NFAg.</param>
        /// <returns>A chave, ou <c>null</c> quando o Id ainda não foi gerado.</returns>
        public static string ObterChave(this NFAgDocumento nfag)
        {
            var id = nfag != null && nfag.infNFAg != null ? nfag.infNFAg.Id : null;
            if (string.IsNullOrEmpty(id)) return null;
            return id.StartsWith(PrefixoId, StringComparison.Ordinal) ? id.Substring(PrefixoId.Length) : id;
        }

        /// <summary>
        /// Gera a chave de acesso a partir dos campos de ide e emit, preenche <c>ide/cDV</c> e o atributo
        /// <c>infNFAg/@Id</c> ("NFAG" + chave).
        /// </summary>
        /// <remarks>
        /// Campos usados (MOC VG §2.1.3): cUF, AAMM de dhEmi, emit/CNPJ, mod (75), serie, nNF, tpEmis, nSiteAutoriz
        /// e cNF (7 dígitos, informado pelo emitente). O cDV é o módulo 11 da chave.
        /// </remarks>
        /// <param name="nfag">NFAg com ide e emit preenchidos.</param>
        /// <returns>A chave de acesso gerada.</returns>
        public static string GerarChave(this NFAgDocumento nfag)
        {
            if (nfag == null || nfag.infNFAg == null || nfag.infNFAg.ide == null || nfag.infNFAg.emit == null)
                throw new InvalidOperationException("A NFAg precisa dos grupos infNFAg/ide e infNFAg/emit para gerar a chave de acesso.");

            var ide = nfag.infNFAg.ide;
            int codigoNumerico;
            if (string.IsNullOrWhiteSpace(ide.cNF) || ide.cNF.Length != 7 || !int.TryParse(ide.cNF, NumberStyles.None, CultureInfo.InvariantCulture, out codigoNumerico))
                throw new InvalidOperationException("O campo ide/cNF deve ter 7 dígitos numéricos.");

            var dados = ChaveFiscal.ObterChaveComSiteAutorizador(ide.cUF, ide.dhEmi, nfag.infNFAg.emit.CNPJ, ide.mod,
                ide.serie, ide.nNF, (int)ide.tpEmis, ide.nSiteAutoriz, codigoNumerico);

            ide.cDV = dados.DigitoVerificador;
            nfag.infNFAg.Id = PrefixoId + dados.Chave;
            return dados.Chave;
        }

        /// <summary>
        /// Assina o grupo infNFAg e preenche <c>Signature</c>.
        /// </summary>
        /// <param name="nfag">NFAg com o Id de infNFAg já gerado (ver <see cref="GerarChave"/>).</param>
        /// <param name="certificado">Certificado digital do emitente, com chave privada.</param>
        public static void Assinar(this NFAgDocumento nfag, X509Certificate2 certificado)
        {
            if (nfag == null || nfag.infNFAg == null) throw new ArgumentNullException(nameof(nfag));
            if (certificado == null) throw new ArgumentNullException(nameof(certificado));
            if (string.IsNullOrEmpty(nfag.infNFAg.Id)) throw new InvalidOperationException("Gere a chave de acesso (infNFAg/@Id) antes de assinar a NFAg.");

            nfag.Signature = null;
            nfag.Signature = AssinaturaDigital.Assina(nfag, nfag.infNFAg.Id, certificado);
        }

        /// <summary>
        /// Preenche <c>infNFAgSupl/qrCodNFAg</c>. Em contingência off-line (tpEmis = 2) inclui o parâmetro
        /// <c>sign</c> (MOC VG §9.2.2).
        /// </summary>
        /// <param name="nfag">NFAg com o Id de infNFAg já gerado.</param>
        /// <param name="urlQrCode">URL do QR Code da UF/ambiente (ver <see cref="Enderecos.EnderecadorNFAg"/>).</param>
        /// <param name="certificado">Certificado que assina a NFAg; obrigatório somente em contingência.</param>
        /// <returns>O conteúdo do QR Code.</returns>
        public static string AdicionarQrCode(this NFAgDocumento nfag, string urlQrCode, X509Certificate2 certificado)
        {
            var chave = nfag.ObterChave();
            if (chave == null) throw new InvalidOperationException("Gere a chave de acesso (infNFAg/@Id) antes de montar o QR Code.");

            var ide = nfag.infNFAg.ide;
            var conteudo = ide.tpEmis == TipoEmissaoNFAg.ContingenciaOffLine
                ? QrCodeNFAg.MontarContingencia(urlQrCode, chave, ide.tpAmb, certificado)
                : QrCodeNFAg.Montar(urlQrCode, chave, ide.tpAmb);

            if (nfag.infNFAgSupl == null) nfag.infNFAgSupl = new InfNFAgSupl();
            nfag.infNFAgSupl.qrCodNFAg = conteudo;
            return conteudo;
        }
    }
}
