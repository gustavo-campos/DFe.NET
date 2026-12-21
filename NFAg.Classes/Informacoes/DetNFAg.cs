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

namespace NFAg.Classes.Informacoes
{
    /// <summary>det - Detalhamento de produtos e serviços (1-990) (MOC Anexo I 1.00l, §3).</summary>
    /// <remarks>O XSD define uma choice: a sequência gTarif, prod, imposto, gProcRef e infAdProd (faturamento normal, conjunto, agregado ou por terceiro) ou o grupo gAgregadora (faturamento agregador, tpFat = 5; NT 2026.004 v1.02, seção 8). Preencha somente um dos ramos.</remarks>
    [Serializable]
    public class DetNFAg
    {
        /// <summary>#82 - nItem - Número do item da NFAg (1 a 990)</summary>
        [XmlAttribute("nItem")]
        public string nItem { get; set; }

        /// <summary>#83 - chNFAgAnt - Chave de acesso da NFAg anterior (TChDFe; opcional, somente nos casos previstos de nota anterior referenciada; obrigatória no faturamento agregador)</summary>
        [XmlAttribute("chNFAgAnt")]
        public string chNFAgAnt { get; set; }

        /// <summary>#84 - nItemAnt - Número do item da NFAg anterior (1-4 dígitos; opcional)</summary>
        [XmlAttribute("nItemAnt")]
        public string nItemAnt { get; set; }

        /// <summary>#85 - gTarif - Grupo de tarifas por período (0-6) (ver <see cref="GTarifNFAg"/>)</summary>
        [XmlElement("gTarif")]
        public List<GTarifNFAg> gTarif { get; set; }

        /// <summary>prod - Dados do produto ou serviço (obrigatório no ramo de faturamento não agregador) (ver <see cref="ProdNFAg"/>)</summary>
        [XmlElement("prod")]
        public ProdNFAg prod { get; set; }

        /// <summary>imposto - Tributos incidentes no produto ou serviço (obrigatório no ramo de faturamento não agregador) (ver <see cref="ImpostoNFAg"/>)</summary>
        [XmlElement("imposto")]
        public ImpostoNFAg imposto { get; set; }

        /// <summary>gProcRef - Grupo de processo referenciado, quando processo judicial ou administrativo altera valores (opcional) (ver <see cref="GProcRefNFAg"/>)</summary>
        [XmlElement("gProcRef")]
        public GProcRefNFAg gProcRef { get; set; }

        /// <summary>#216 - infAdProd - Informações adicionais do produto (1-500; opcional)</summary>
        [XmlElement("infAdProd")]
        public string infAdProd { get; set; }

        /// <summary>gAgregadora - Grupo da nota agregadora, informado somente para tpFat = 5 e em lugar dos grupos acima (NT 2026.004 v1.02, seção 8) (ver <see cref="GAgregadoraNFAg"/>)</summary>
        [XmlElement("gAgregadora")]
        public GAgregadoraNFAg gAgregadora { get; set; }
    }
}
