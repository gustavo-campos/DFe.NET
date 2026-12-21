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
using NFAg.Classes.Flags;
using NFAg.Classes.Formatacao;

namespace NFAg.Classes.Informacoes
{
    /// <summary>prod - Dados do produto ou serviço (MOC Anexo I 1.00l, §3; vItemLiq/vProdLiq pela NT 2026.004 v1.02, seção 2).</summary>
    /// <remarks>A biblioteca não calcula valores: vProd, vItemLiq e vProdLiq são escritos como informados (vProdLiq = vItemLiq x qFaturada é regra de validação da SEFAZ, cStat 1050).</remarks>
    [Serializable]
    public class ProdNFAg
    {
        /// <summary>indOrigemQtd - Indicador da origem da quantidade faturada (TOrigemQtdAG; 8 - Mínimo pela NT 2026.004 v1.02, seção 7)</summary>
        [XmlElement("indOrigemQtd")]
        public OrigemQuantidadeNFAg indOrigemQtd { get; set; }

        /// <summary>#93 - gMedicao - Grupo que relaciona o item à medição e à medida (opcional) (ver <see cref="GMedicaoNFAg"/>)</summary>
        [XmlElement("gMedicao")]
        public GMedicaoNFAg gMedicao { get; set; }

        /// <summary>#105 - cProd - Código do produto ou serviço (1-60)</summary>
        [XmlElement("cProd")]
        public string cProd { get; set; }

        /// <summary>xProd - Descrição do produto ou serviço (1-120)</summary>
        [XmlElement("xProd")]
        public string xProd { get; set; }

        /// <summary>cClass - Código de classificação do item da NFAg (7 dígitos; tabela cClass do Portal da NFAg; códigos iniciados por 5 deduzem do total, MOC Visão Geral 1.00l, §7.7)</summary>
        [XmlElement("cClass")]
        public string cClass { get; set; }

        /// <summary>#109 - tpCategoria - Categoria da ligação (sequência opcional com xCategoria e qEconomias)</summary>
        [XmlElement("tpCategoria")]
        public CategoriaLigacaoNFAg? tpCategoria { get; set; }

        /// <summary>Indica ao XmlSerializer se <see cref="tpCategoria"/> deve ser serializado.</summary>
        public bool tpCategoriaSpecified { get { return tpCategoria.HasValue; } }

        /// <summary>#110 - xCategoria - Detalhamento da categoria (1-200; opcional)</summary>
        [XmlElement("xCategoria")]
        public string xCategoria { get; set; }

        /// <summary>#111 - qEconomias - Quantidade de economias (1-5; opcional)</summary>
        [XmlElement("qEconomias")]
        public string qEconomias { get; set; }

        /// <summary>#112 - uMed - Unidade básica de medida: 1 - m³; 2 - Litros; 5 - Unidade; 6 - Tonelada</summary>
        [XmlElement("uMed")]
        public UnidadeMedidaItemNFAg uMed { get; set; }

        /// <summary>#113 - qFaturada - Quantidade faturada (TDec_1100_1104)</summary>
        [XmlIgnore]
        public decimal qFaturada { get; set; }

        /// <summary>Proxy de serialização de <see cref="qFaturada"/>.</summary>
        [XmlElement("qFaturada")]
        public string ProxyqFaturada
        {
            get { return FormatacaoDecimal.Formatar(qFaturada, 2, 4, "qFaturada"); }
            set { qFaturada = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>vItem - Valor unitário do item (TDec_1302_1310)</summary>
        [XmlIgnore]
        public decimal vItem { get; set; }

        /// <summary>Proxy de serialização de <see cref="vItem"/>.</summary>
        [XmlElement("vItem")]
        public string ProxyvItem
        {
            get { return FormatacaoDecimal.Formatar(vItem, 2, 10, "vItem"); }
            set { vItem = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>fatorPoluicao - Fator de poluição, multiplicado ao vItem, obrigatoriamente maior que 1 (TDec_1100_1104; opcional)</summary>
        [XmlIgnore]
        public decimal? fatorPoluicao { get; set; }

        /// <summary>Proxy de serialização de <see cref="fatorPoluicao"/>.</summary>
        [XmlElement("fatorPoluicao")]
        public string ProxyfatorPoluicao
        {
            get { return FormatacaoDecimal.Formatar(fatorPoluicao, 2, 4, "fatorPoluicao"); }
            set { fatorPoluicao = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vProd - Valor total do item, desconsiderados IBS e CBS (TDec_1302_1310; NT 2026.004 v1.02, seção 1)</summary>
        [XmlIgnore]
        public decimal vProd { get; set; }

        /// <summary>Proxy de serialização de <see cref="vProd"/>.</summary>
        [XmlElement("vProd")]
        public string ProxyvProd
        {
            get { return FormatacaoDecimal.Formatar(vProd, 2, 10, "vProd"); }
            set { vProd = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>vItemLiq - Valor unitário do item sem tributos (TDec_1302_1310; sequência opcional com vProdLiq; NT 2026.004 v1.02, seção 2)</summary>
        [XmlIgnore]
        public decimal? vItemLiq { get; set; }

        /// <summary>Proxy de serialização de <see cref="vItemLiq"/>.</summary>
        [XmlElement("vItemLiq")]
        public string ProxyvItemLiq
        {
            get { return FormatacaoDecimal.Formatar(vItemLiq, 2, 10, "vItemLiq"); }
            set { vItemLiq = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vProdLiq - Valor líquido total do item sem tributos (TDec_1302_1310; obrigatório junto com vItemLiq; NT 2026.004 v1.02, seção 2)</summary>
        [XmlIgnore]
        public decimal? vProdLiq { get; set; }

        /// <summary>Proxy de serialização de <see cref="vProdLiq"/>.</summary>
        [XmlElement("vProdLiq")]
        public string ProxyvProdLiq
        {
            get { return FormatacaoDecimal.Formatar(vProdLiq, 2, 10, "vProdLiq"); }
            set { vProdLiq = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#117 - indDevolucao - Indicador de devolução do valor do item: 1 - Devolução (opcional)</summary>
        [XmlElement("indDevolucao")]
        public IndicadorSimNFAg? indDevolucao { get; set; }

        /// <summary>Indica ao XmlSerializer se <see cref="indDevolucao"/> deve ser serializado.</summary>
        public bool indDevolucaoSpecified { get { return indDevolucao.HasValue; } }

        /// <summary>gPagAntecipado - Grupo de antecipação de pagamento, permitido somente para tpPagAnt = 3 (opcional; NT 2026.002 v1.00, seção 6) (ver <see cref="GPagAntecipadoNFAg"/>)</summary>
        [XmlElement("gPagAntecipado")]
        public GPagAntecipadoNFAg gPagAntecipado { get; set; }
    }
}
