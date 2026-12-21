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
using NFAg.Classes.Servicos;

namespace NFAg.Utils.Enderecos
{
    /// <summary>
    /// Endereços dos webservices da NFAg de um autorizador em um ambiente.
    /// </summary>
    public class UrlNFAg
    {
        /// <summary>Autorizador ao qual os endereços pertencem.</summary>
        public AutorizadorNFAg Autorizador { get; set; }

        /// <summary>URL do webservice NFAgRecepcao (recepção síncrona da NFAg; MOC Visão Geral, §4.2 "Serviço de Recepção NFAg").</summary>
        public string NFAgRecepcao { get; set; }

        /// <summary>URL do webservice NFAgConsulta (consulta da situação; MOC Visão Geral, §4.3 "Serviço de Consulta Situação da NFAg").</summary>
        public string NFAgConsulta { get; set; }

        /// <summary>URL do webservice NFAgStatusServico (status do serviço; MOC Visão Geral, §4.4 "Serviço de Consulta Status do Serviço de Autorização").</summary>
        public string NFAgStatusServico { get; set; }

        /// <summary>URL do webservice NFAgRecepcaoEvento (recepção de eventos; MOC Visão Geral §3.6 e cap. 5).</summary>
        public string NFAgRecepcaoEvento { get; set; }

        /// <summary>
        /// URL base do QR Code (tag <c>qrCodNFAg</c>), à qual se acrescenta <c>?chNFAg=...&amp;tpAmb=...</c>
        /// (MOC Visão Geral §9.2).
        /// </summary>
        public string QrCode { get; set; }

        /// <summary>
        /// Namespace e soapAction da recepção; <c>null</c> usa o padrão da SVRS (<c>NFAgRecepcao/nfagRecepcao</c>).
        /// </summary>
        public ContratoSoapNFAg ContratoRecepcao { get; set; }

        /// <summary>
        /// Namespace e soapAction da consulta; <c>null</c> usa o padrão da SVRS (<c>NFAgConsulta/nfagConsultaNF</c>).
        /// </summary>
        public ContratoSoapNFAg ContratoConsulta { get; set; }

        /// <summary>
        /// Namespace e soapAction do status do serviço; <c>null</c> usa o padrão da SVRS (<c>NFAgStatusServico/nfagStatusServicoNF</c>).
        /// </summary>
        public ContratoSoapNFAg ContratoStatusServico { get; set; }

        /// <summary>
        /// Namespace e soapAction da recepção de eventos; <c>null</c> usa o padrão da SVRS (<c>NFAgRecepcaoEvento/nfagRecepcaoEvento</c>).
        /// </summary>
        public ContratoSoapNFAg ContratoRecepcaoEvento { get; set; }
    }
}
