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
using NFCom.Classes.Tributacao;

namespace NFCom.Classes.Servicos.Evento
{
    /// <summary>
    /// evVincPgto - Evento de vinculação da transação de pagamento com o DFe, tpEvento 110300
    /// (evVincPgto_v1.00.xsd; NT 2026.001 v1.01).
    /// </summary>
    [Serializable]
    [XmlRoot("evVincPgto", Namespace = "http://www.portalfiscal.inf.br/nfcom")]
    public class EvVincPgto : DetalheEventoNFCom
    {
        /// <summary>
        /// #1 - descEvento - Descrição do Evento (NT 2026.001 v1.01). O XSD aceita "Vinculação do Pagamento" ou
        /// "Vinculacao do Pagamento"; padrão "Vinculação do Pagamento".
        /// </summary>
        [XmlElement("descEvento")]
        public string descEvento { get; set; } = "Vinculação do Pagamento";

        /// <summary>#2 - nProt - Número do protocolo de autorização do DFe (TProt, 16) (NT 2026.001 v1.01).</summary>
        [XmlElement("nProt")]
        public string nProt { get; set; }

        /// <summary>#3 - pgto - Vinculação com o pagamento (TPagamentoRTC, ver <see cref="PagamentoRTC"/>) (NT 2026.001 v1.01).</summary>
        [XmlElement("pgto")]
        public PagamentoRTC pgto { get; set; }
    }
}
