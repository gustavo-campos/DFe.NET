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
using NFCom.Classes.Flags;

namespace NFCom.Classes.Informacoes
{
    /// <summary>#87 - det - Detalhamento de Produtos e Serviços.</summary>
    [Serializable]
    public class DetNFCom
    {
        /// <summary>#88 - nItem - Número do item da NFCom (atributo; 1 a 9999 pelo pattern)</summary>
        [XmlAttribute("nItem")]
        public string nItem { get; set; }

        /// <summary>#89 - chNFComAnt - Chave de Acesso da NFCom anterior (atributo opcional; apenas nos casos previstos de nota anterior referenciada)</summary>
        [XmlAttribute("chNFComAnt")]
        public string chNFComAnt { get; set; }

        /// <summary>#90 - nItemAnt - Número do item da NFCom anterior (atributo opcional; apenas nos casos previstos de nota anterior referenciada)</summary>
        [XmlAttribute("nItemAnt")]
        public string nItemAnt { get; set; }

        /// <summary>indNFComAntPapelFatCentral - Indicador de Nota anterior em papel no faturamento centralizado: a NFCom anterior não é eletrônica (atributo opcional; NT 2024.002 v1.00, sem nº no MOC)</summary>
        [XmlIgnore]
        public IndicadorSimNFCom? indNFComAntPapelFatCentral { get; set; }

        /// <summary>Proxy de serialização do atributo opcional <see cref="indNFComAntPapelFatCentral"/> (atributo ausente quando nulo).</summary>
        [XmlAttribute("indNFComAntPapelFatCentral")]
        public string ProxyindNFComAntPapelFatCentral
        {
            get { return indNFComAntPapelFatCentral.HasValue ? "1" : null; }
            set { indNFComAntPapelFatCentral = value == "1" ? IndicadorSimNFCom.Sim : (IndicadorSimNFCom?)null; }
        }

        /// <summary>#91 - prod - Dados do Produto ou Serviço (ver <see cref="ProdNFCom"/>)</summary>
        [XmlElement("prod")]
        public ProdNFCom prod { get; set; }

        /// <summary>#105 - imposto - Tributos incidentes no Produto ou Serviço (TImp) (ver <see cref="ImpostoNFCom"/>)</summary>
        [XmlElement("imposto")]
        public ImpostoNFCom imposto { get; set; }

        /// <summary>#179 - gProcRef - Grupo Processo referenciado (opcional; apenas quando processo judicial ou administrativo altera valores) (ver <see cref="GProcRef"/>)</summary>
        [XmlElement("gProcRef")]
        public GProcRef gProcRef { get; set; }

        /// <summary>#194 - gRessarc - Grupo de Informações detalhadas de item de cClass de Ressarcimento (opcional) (ver <see cref="GRessarc"/>)</summary>
        [XmlElement("gRessarc")]
        public GRessarc gRessarc { get; set; }

        /// <summary>#200 - infAdProd - Informações adicionais do produto (norma referenciada, informações complementares, etc; 1-500; opcional)</summary>
        [XmlElement("infAdProd")]
        public string infAdProd { get; set; }
    }
}
