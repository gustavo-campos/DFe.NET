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
using DFe.Classes.Entidades;
using DFe.Classes.Flags;

namespace NFCom.Utils.Enderecos
{
    /// <summary>
    /// Resolve o autorizador e os endereços dos webservices da NFCom por UF e ambiente.
    /// </summary>
    /// <remarks>
    /// Fonte: Portal da NFCom, página "Serviços" (https://dfe-portal.svrs.rs.gov.br/NFCOM/Servicos), consultada
    /// em 15/12/2026. O portal não publica a URL do QR Code de homologação de MG; usa-se a de produção, pois o
    /// parâmetro <c>tpAmb</c> do QR Code identifica o ambiente (mesma prática da SVRS e de MS, que publicam uma
    /// única URL para os dois ambientes).
    /// </remarks>
    public static class EnderecadorNFCom
    {
        /// <summary>
        /// Devolve o autorizador da NFCom para a UF do emitente.
        /// </summary>
        /// <param name="uf">UF do emitente (cUF).</param>
        /// <returns>MG, MS e MT têm autorizador próprio; as demais UFs usam a SVRS.</returns>
        public static AutorizadorNFCom ObterAutorizador(Estado uf)
        {
            switch (uf)
            {
                case Estado.MG: return AutorizadorNFCom.MG;
                case Estado.MS: return AutorizadorNFCom.MS;
                case Estado.MT: return AutorizadorNFCom.MT;
                default: return AutorizadorNFCom.SVRS;
            }
        }

        /// <summary>
        /// Devolve os endereços dos webservices da NFCom para a UF do emitente e o ambiente.
        /// </summary>
        /// <param name="uf">UF do emitente (cUF).</param>
        /// <param name="ambiente">Ambiente (tpAmb).</param>
        /// <returns>Os endereços do autorizador da UF no ambiente informado.</returns>
        public static UrlNFCom ObterUrls(Estado uf, TipoAmbiente ambiente)
        {
            return ObterUrls(ObterAutorizador(uf), ambiente);
        }

        /// <summary>
        /// Devolve os endereços dos webservices de um autorizador da NFCom no ambiente informado.
        /// </summary>
        /// <param name="autorizador">Autorizador.</param>
        /// <param name="ambiente">Ambiente (tpAmb).</param>
        /// <returns>Os endereços do autorizador.</returns>
        public static UrlNFCom ObterUrls(AutorizadorNFCom autorizador, TipoAmbiente ambiente)
        {
            var producao = ambiente == TipoAmbiente.Producao;
            switch (autorizador)
            {
                case AutorizadorNFCom.MG:
                {
                    var host = producao ? "https://nfcom.fazenda.mg.gov.br" : "https://hnfcom.fazenda.mg.gov.br";
                    return Montar(autorizador, host + "/nfcom/services/{0}", "https://portalnfcom.fazenda.mg.gov.br/qrcode");
                }
                case AutorizadorNFCom.MS:
                {
                    var host = producao ? "https://nfcom.sefaz.ms.gov.br" : "https://hom.nfcom.sefaz.ms.gov.br";
                    return Montar(autorizador, host + "/ws/{0}", "https://www.dfe.ms.gov.br/nfcom/qrcode");
                }
                case AutorizadorNFCom.MT:
                {
                    var host = producao ? "https://www.sefaz.mt.gov.br" : "https://homologacao.sefaz.mt.gov.br";
                    return Montar(autorizador, host + "/nfcom/services/{0}", host + "/nfcom-ext-fe/qrcode");
                }
                case AutorizadorNFCom.SVRS:
                {
                    var host = producao ? "https://nfcom.svrs.rs.gov.br" : "https://nfcom-homologacao.svrs.rs.gov.br";
                    return Montar(autorizador, host + "/WS/{0}/{0}.asmx", "https://dfe-portal.svrs.rs.gov.br/nfcom/qrCode");
                }
                default:
                    throw new ArgumentOutOfRangeException(nameof(autorizador), autorizador, "Autorizador da NFCom não suportado.");
            }
        }

        private static UrlNFCom Montar(AutorizadorNFCom autorizador, string modelo, string qrCode)
        {
            return new UrlNFCom
            {
                Autorizador = autorizador,
                NFComRecepcao = string.Format(modelo, "NFComRecepcao"),
                NFComConsulta = string.Format(modelo, "NFComConsulta"),
                NFComStatusServico = string.Format(modelo, "NFComStatusServico"),
                NFComRecepcaoEvento = string.Format(modelo, "NFComRecepcaoEvento"),
                QrCode = qrCode
            };
        }
    }
}
