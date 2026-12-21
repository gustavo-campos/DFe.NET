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
using NFAg.Classes.Servicos;

namespace NFAg.Utils.Enderecos
{
    /// <summary>
    /// Resolve o autorizador e os endereços dos webservices da NFAg por UF e ambiente.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Fonte: Portal da NFAg, página "Serviços" (https://dfe-portal.svrs.rs.gov.br/NFAG/Servicos), e os <c>?wsdl</c> de
    /// homologação, conferidos em 21/12/2026. A SVRS é o único autorizador: todas as UFs usam os mesmos endereços.
    /// </para>
    /// <para>
    /// Serviços (MOC Visão Geral 1.00l, §3.2.2, §4.2 a §4.4 e cap. 12): NFAgRecepcao (recepção síncrona, mensagem compactada em
    /// GZip + Base64), NFAgConsulta, NFAgStatusServico e NFAgRecepcaoEvento. Não há serviço de distribuição (DistDFe).
    /// </para>
    /// <para>
    /// URL do QR Code (MOC Visão Geral §9.2): <c>https://dfe-portal.svrs.rs.gov.br/nfag/qrCode</c>, a mesma em produção e
    /// homologação, pois o parâmetro <c>tpAmb</c> do QR Code identifica o ambiente.
    /// </para>
    /// </remarks>
    public static class EnderecadorNFAg
    {
        /// <summary>URL do QR Code da SVRS (produção e homologação).</summary>
        public const string QrCodeSvrs = "https://dfe-portal.svrs.rs.gov.br/nfag/qrCode";

        /// <summary>
        /// Devolve o autorizador da NFAg para a UF do emitente.
        /// </summary>
        /// <param name="uf">UF do emitente (cUF).</param>
        /// <returns>Sempre <see cref="AutorizadorNFAg.SVRS"/>, único autorizador da NFAg.</returns>
        public static AutorizadorNFAg ObterAutorizador(Estado uf)
        {
            return AutorizadorNFAg.SVRS;
        }

        /// <summary>
        /// Devolve os endereços dos webservices da NFAg para a UF do emitente e o ambiente.
        /// </summary>
        /// <param name="uf">UF do emitente (cUF).</param>
        /// <param name="ambiente">Ambiente (tpAmb).</param>
        /// <returns>Os endereços da SVRS no ambiente informado.</returns>
        public static UrlNFAg ObterUrls(Estado uf, TipoAmbiente ambiente)
        {
            return ObterUrls(ObterAutorizador(uf), ambiente);
        }

        /// <summary>
        /// Devolve os endereços dos webservices de um autorizador da NFAg no ambiente informado.
        /// </summary>
        /// <param name="autorizador">Autorizador.</param>
        /// <param name="ambiente">Ambiente (tpAmb).</param>
        /// <returns>Os endereços do autorizador.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Quando o autorizador não é suportado.</exception>
        public static UrlNFAg ObterUrls(AutorizadorNFAg autorizador, TipoAmbiente ambiente)
        {
            if (autorizador != AutorizadorNFAg.SVRS)
                throw new ArgumentOutOfRangeException(nameof(autorizador), autorizador, "Autorizador da NFAg não suportado.");

            var baseUrl = ambiente == TipoAmbiente.Producao
                ? "https://nfag.svrs.rs.gov.br/WS/"
                : "https://nfag-homologacao.svrs.rs.gov.br/WS/";

            return new UrlNFAg
            {
                Autorizador = autorizador,
                NFAgRecepcao = baseUrl + "NFAgRecepcao/NFAgRecepcao.asmx",
                NFAgConsulta = baseUrl + "NFAgConsulta/NFAgConsulta.asmx",
                NFAgStatusServico = baseUrl + "NFAgStatusServico/NFAgStatusServico.asmx",
                NFAgRecepcaoEvento = baseUrl + "NFAgRecepcaoEvento/NFAgRecepcaoEvento.asmx",
                QrCode = QrCodeSvrs
            };
        }
    }
}
