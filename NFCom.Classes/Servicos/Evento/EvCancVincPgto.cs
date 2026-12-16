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
using System.Xml.Serialization;

namespace NFCom.Classes.Servicos.Evento
{
    /// <summary>
    /// IP01 - evCancVincPgto - Evento de cancelamento da vinculação do pagamento, tpEvento 110301
    /// (evCancVincPgto_v1.00.xsd; NT 2026.001 v1.01).
    /// </summary>
    [Serializable]
    [XmlRoot("evCancVincPgto", Namespace = "http://www.portalfiscal.inf.br/nfcom")]
    public class EvCancVincPgto : DetalheEventoNFCom
    {
        /// <summary>
        /// IP02 - descEvento - Descrição do Evento (NT 2026.001 v1.01). O XSD aceita "Cancelamento da vinculação do pagamento" ou
        /// "Cancelamento da vinculacao do pagamento" (com "v" e "p" minúsculos; a NT grafa "Cancelamento da Vinculação do Pagamento" — vale o XSD);
        /// padrão "Cancelamento da vinculação do pagamento".
        /// </summary>
        [XmlElement("descEvento")]
        public string descEvento { get; set; } = "Cancelamento da vinculação do pagamento";

        /// <summary>IP03 - nProt - Número do protocolo de autorização do DFe (TProt, 16) (NT 2026.001 v1.01).</summary>
        [XmlElement("nProt")]
        public string nProt { get; set; }

        /// <summary>IP04 - nProtVincPgto - Número do protocolo de autorização do evento de vinculação de pagamento a ser cancelado (TProt, 16) (NT 2026.001 v1.01).</summary>
        [XmlElement("nProtVincPgto")]
        public string nProtVincPgto { get; set; }
    }
}
