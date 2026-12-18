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

namespace NF3e.Utils.Enderecos
{
    /// <summary>
    /// Resolve o autorizador e os endereços dos webservices da NF3e por UF e ambiente.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Fonte: Portal da NF3e, página "Serviços" (https://dfe-portal.svrs.rs.gov.br/NF3E/Servicos), consultada
    /// em 18/12/2026. O portal publica autorizadores próprios para MG, MS, MT e PR; as demais UFs são atendidas
    /// pela SEFAZ Virtual do RS (MOC Visão Geral 1.00a §3.8 "SEFAZ virtual").
    /// </para>
    /// <para>
    /// Desde a NT 2024.002 v1.01 a recepção é apenas síncrona (NF3eRecepcaoSinc); o serviço de lotes foi desativado.
    /// </para>
    /// <para>
    /// URL do QR Code (MOC Visão Geral §9): MG, MT, SVRS e SC (que usa a SVRS para os webservices) publicam a
    /// URL. MG publica só a de produção, usada também em homologação, pois o parâmetro <c>tpAmb</c> do QR Code
    /// identifica o ambiente. MS e PR não publicam URL de QR Code no portal: usa-se a da SVRS, e o emissor pode
    /// informar outros endereços em <c>ConfiguracaoServicoNF3e.Urls</c>.
    /// </para>
    /// </remarks>
    public static class EnderecadorNF3e
    {
        /// <summary>URL do QR Code da SVRS (produção e homologação).</summary>
        public const string QrCodeSvrs = "https://dfe-portal.svrs.rs.gov.br/nf3e/qrCode";

        /// <summary>
        /// Devolve o autorizador da NF3e para a UF do emitente.
        /// </summary>
        /// <param name="uf">UF do emitente (cUF).</param>
        /// <returns>MG, MS, MT e PR têm autorizador próprio; as demais UFs usam a SVRS.</returns>
        public static AutorizadorNF3e ObterAutorizador(Estado uf)
        {
            switch (uf)
            {
                case Estado.MG: return AutorizadorNF3e.MG;
                case Estado.MS: return AutorizadorNF3e.MS;
                case Estado.MT: return AutorizadorNF3e.MT;
                case Estado.PR: return AutorizadorNF3e.PR;
                default: return AutorizadorNF3e.SVRS;
            }
        }

        /// <summary>
        /// Devolve os endereços dos webservices da NF3e para a UF do emitente e o ambiente.
        /// </summary>
        /// <param name="uf">UF do emitente (cUF).</param>
        /// <param name="ambiente">Ambiente (tpAmb).</param>
        /// <returns>Os endereços do autorizador da UF no ambiente informado (SC usa a SVRS, com URL de QR Code própria).</returns>
        public static UrlNF3e ObterUrls(Estado uf, TipoAmbiente ambiente)
        {
            var urls = ObterUrls(ObterAutorizador(uf), ambiente);
            if (uf == Estado.SC)
                urls.QrCode = ambiente == TipoAmbiente.Producao
                    ? "https://sat.sef.sc.gov.br/nf3e/consulta"
                    : "https://sathomologa.sef.sc.gov.br/nf3e/consulta";

            return urls;
        }

        /// <summary>
        /// Devolve os endereços dos webservices de um autorizador da NF3e no ambiente informado.
        /// </summary>
        /// <param name="autorizador">Autorizador.</param>
        /// <param name="ambiente">Ambiente (tpAmb).</param>
        /// <returns>Os endereços do autorizador.</returns>
        public static UrlNF3e ObterUrls(AutorizadorNF3e autorizador, TipoAmbiente ambiente)
        {
            var producao = ambiente == TipoAmbiente.Producao;
            switch (autorizador)
            {
                case AutorizadorNF3e.MG:
                {
                    var host = producao ? "https://nf3e.fazenda.mg.gov.br" : "https://hnf3e.fazenda.mg.gov.br";
                    return Montar(autorizador, host + "/nf3e/services/", "NF3eRecepcaoSinc", "NF3eConsulta", "NF3eStatusServico", "NF3eRecepcaoEvento",
                        "https://portalsped.fazenda.mg.gov.br/portalnf3e/sistema/qrcode.xhtml");
                }
                case AutorizadorNF3e.MS:
                {
                    var host = producao ? "https://nf3e.sefaz.ms.gov.br" : "https://hom.nf3e.sefaz.ms.gov.br";
                    return Montar(autorizador, host + "/ws/", "NF3eRecepcaoSinc", "NF3eConsulta", "NF3eStatusServico", "NF3eRecepcaoEvento", QrCodeSvrs);
                }
                case AutorizadorNF3e.MT:
                {
                    var host = producao ? "https://nfe.sefaz.mt.gov.br" : "https://homologacao.sefaz.mt.gov.br";
                    var qrCode = producao ? "https://www.sefaz.mt.gov.br/nf3e/QRCode" : "https://homologacao.sefaz.mt.gov.br/nf3e/QRCode";
                    return Montar(autorizador, host + "/nf3ews/services/", "NF3eRecepcao", "NF3eConsultaNF", "NF3eStatusServico", "NF3eRecepcaoEvento", qrCode);
                }
                case AutorizadorNF3e.PR:
                {
                    var host = producao ? "https://nf3e.fazenda.pr.gov.br" : "https://homologacao.nf3e.fazenda.pr.gov.br";
                    return Montar(autorizador, host + "/nf3e/", "NF3eRecepcaoSinc", "NF3eConsulta", "NF3eStatusServico", "NF3eRecepcaoEvento", QrCodeSvrs);
                }
                case AutorizadorNF3e.SVRS:
                {
                    var host = producao ? "https://nf3e.svrs.rs.gov.br" : "https://nf3e-homologacao.svrs.rs.gov.br";
                    return Montar(autorizador, host + "/ws/", "nf3eRecepcaoSinc/nf3eRecepcaoSinc.asmx", "nf3eConsulta/nf3eConsulta.asmx",
                        "nf3eStatusServico/nf3eStatusServico.asmx", "nf3eRecepcaoEvento/nf3eRecepcaoEvento.asmx", QrCodeSvrs);
                }
                default:
                    throw new ArgumentOutOfRangeException(nameof(autorizador), autorizador, "Autorizador da NF3e não suportado.");
            }
        }

        private static UrlNF3e Montar(AutorizadorNF3e autorizador, string baseUrl, string recepcao, string consulta, string status, string evento, string qrCode)
        {
            return new UrlNF3e
            {
                Autorizador = autorizador,
                NF3eRecepcao = baseUrl + recepcao,
                NF3eConsulta = baseUrl + consulta,
                NF3eStatusServico = baseUrl + status,
                NF3eRecepcaoEvento = baseUrl + evento,
                QrCode = qrCode
            };
        }
    }
}
