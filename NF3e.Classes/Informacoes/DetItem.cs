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
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NF3e.Classes.Informacoes
{
    /// <summary>#124 - detItem - Detalhamento do item.</summary>
    [Serializable]
    public class DetItem
    {
        /// <summary>#125 - nItemAnt - Número do item da NF3e anterior (opcional; NF3e de ajuste)</summary>
        [XmlAttribute("nItemAnt")]
        public string nItemAnt { get; set; }

        /// <summary>#126 - gTarif - Grupo de tarifas por período (0-6) (ver <see cref="GTarif"/>)</summary>
        [XmlElement("gTarif")]
        public List<GTarif> gTarif { get; set; }

        /// <summary>#138 - gAdBand - Grupo de adicional de bandeira tarifária (0-3) (ver <see cref="GAdBand"/>)</summary>
        [XmlElement("gAdBand")]
        public List<GAdBand> gAdBand { get; set; }

        /// <summary>#145 - prod - Dados do produto ou serviço (ver <see cref="ProdNF3e"/>)</summary>
        [XmlElement("prod")]
        public ProdNF3e prod { get; set; }

        /// <summary>#172 - imposto - Tributos incidentes no produto ou serviço (TImp) (ver <see cref="ImpostoNF3e"/>)</summary>
        [XmlElement("imposto")]
        public ImpostoNF3e imposto { get; set; }

        /// <summary>#234 - gProcRef - Grupo de processo referenciado (opcional) (ver <see cref="GProcRef"/>)</summary>
        [XmlElement("gProcRef")]
        public GProcRef gProcRef { get; set; }

        /// <summary>#247 - gContab - Grupo de informações contábeis (0-99) (ver <see cref="GContab"/>)</summary>
        [XmlElement("gContab")]
        public List<GContab> gContab { get; set; }

        /// <summary>#252 - infAdProd - Informações adicionais do produto (opcional)</summary>
        [XmlElement("infAdProd")]
        public string infAdProd { get; set; }
    }
}
