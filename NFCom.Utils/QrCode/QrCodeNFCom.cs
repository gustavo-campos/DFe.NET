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
using System.Security.Cryptography.X509Certificates;
using System.Text;
using DFe.Classes.Flags;
using DFe.Utils.Assinatura;

namespace NFCom.Utils.QrCode
{
    /// <summary>
    /// Monta o conteúdo do QR Code da NFCom (tag <c>infNFComSupl/qrCodNFCom</c>).
    /// </summary>
    /// <remarks>
    /// Regras do MOC da NFCom, Visão Geral, §9.2:
    /// <list type="bullet">
    /// <item><description>Emissão normal: <c>{URL}?chNFCom={chave}&amp;tpAmb={1|2}</c>.</description></item>
    /// <item><description>Contingência off-line: acrescenta <c>&amp;sign=</c> com a assinatura RSA-SHA1, em Base64, do valor
    /// de <c>chNFCom</c> (44 caracteres), feita com o certificado que assina a NFCom.</description></item>
    /// </list>
    /// A URL de cada UF/ambiente é publicada no Portal da NFCom (ver <see cref="Enderecos.EnderecadorNFCom"/>).
    /// </remarks>
    public static class QrCodeNFCom
    {
        /// <summary>
        /// Monta o QR Code de uma NFCom em emissão normal.
        /// </summary>
        /// <param name="urlQrCode">URL do QR Code da UF/ambiente.</param>
        /// <param name="chave">Chave de acesso da NFCom (44 caracteres).</param>
        /// <param name="ambiente">Ambiente (tpAmb).</param>
        /// <returns>O conteúdo da tag <c>qrCodNFCom</c>.</returns>
        public static string Montar(string urlQrCode, string chave, TipoAmbiente ambiente)
        {
            if (string.IsNullOrWhiteSpace(urlQrCode)) throw new ArgumentException("A URL do QR Code deve ser informada.", nameof(urlQrCode));
            if (chave == null || chave.Length != 44) throw new ArgumentException("A chave de acesso da NFCom deve ter 44 caracteres.", nameof(chave));

            return urlQrCode.TrimEnd('?') + "?chNFCom=" + chave + "&tpAmb=" + (int)ambiente;
        }

        /// <summary>
        /// Monta o QR Code de uma NFCom em contingência off-line, com o parâmetro <c>sign</c>.
        /// </summary>
        /// <param name="urlQrCode">URL do QR Code da UF/ambiente.</param>
        /// <param name="chave">Chave de acesso da NFCom (44 caracteres).</param>
        /// <param name="ambiente">Ambiente (tpAmb).</param>
        /// <param name="certificado">Certificado digital (com chave privada) que assina a NFCom.</param>
        /// <returns>O conteúdo da tag <c>qrCodNFCom</c>.</returns>
        public static string MontarContingencia(string urlQrCode, string chave, TipoAmbiente ambiente, X509Certificate2 certificado)
        {
            if (certificado == null) throw new ArgumentNullException(nameof(certificado));

            var assinatura = AssinaturaDigital.CriarAssinaturaPkcs1(certificado, Encoding.UTF8.GetBytes(chave ?? string.Empty));
            return Montar(urlQrCode, chave, ambiente) + "&sign=" + Convert.ToBase64String(assinatura);
        }
    }
}
