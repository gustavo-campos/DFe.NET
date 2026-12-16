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
using System.Globalization;
using System.Xml.Serialization;
using NFCom.Classes.Flags;
using NFCom.Classes.Formatacao;

namespace NFCom.Classes.Informacoes
{
    /// <summary>#91 - prod - Dados do Produto ou Serviço.</summary>
    [Serializable]
    public class ProdNFCom
    {
        /// <summary>#92 - cProd - Código do produto ou serviço</summary>
        [XmlElement("cProd")]
        public string cProd { get; set; }

        /// <summary>#93 - xProd - Descrição do produto ou serviço</summary>
        [XmlElement("xProd")]
        public string xProd { get; set; }

        /// <summary>#94 - cClass - Código de classificação (Tabela de Classificação de Item da NFCom; 7 dígitos)</summary>
        [XmlElement("cClass")]
        public string cClass { get; set; }

        /// <summary>#95 - CFOP - CFOP (opcional)</summary>
        [XmlElement("CFOP")]
        public string CFOP { get; set; }

        /// <summary>#96 - CNPJLD - CNPJ da operadora LD que irá lançar o item de cofaturamento em nota do tipo faturamento 2 (opcional)</summary>
        [XmlElement("CNPJLD")]
        public string CNPJLD { get; set; }

        /// <summary>#97 - uMed - Unidade Básica de Medida: 1 - Minuto; 2 - MB; 3 - GB; 4 - UN</summary>
        [XmlElement("uMed")]
        public UnidadeMedidaNFCom uMed { get; set; }

        /// <summary>#98 - qFaturada - Quantidade Faturada (TDec_1100_1104: 11 inteiras, 2 a 4 decimais quando houver)</summary>
        [XmlIgnore]
        public decimal qFaturada { get; set; }

        /// <summary>Proxy de serialização de <see cref="qFaturada"/>.</summary>
        [XmlElement("qFaturada")]
        public string ProxyqFaturada
        {
            get { return FormatacaoDecimal.Formatar(qFaturada, 2, 4, "qFaturada"); }
            set { qFaturada = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#99 - vItem - Valor unitário do item (TDec_1302_1308: 13 inteiras, 2 a 8 decimais)</summary>
        [XmlIgnore]
        public decimal vItem { get; set; }

        /// <summary>Proxy de serialização de <see cref="vItem"/>.</summary>
        [XmlElement("vItem")]
        public string ProxyvItem
        {
            get { return FormatacaoDecimal.Formatar(vItem, 2, 8, "vItem"); }
            set { vItem = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#100 - vDesc - Valor do Desconto (TDec_1302Opc; opcional)</summary>
        [XmlIgnore]
        public decimal? vDesc { get; set; }

        /// <summary>Proxy de serialização de <see cref="vDesc"/>.</summary>
        [XmlElement("vDesc")]
        public string ProxyvDesc
        {
            get { return FormatacaoDecimal.Formatar(vDesc, 2, 2, "vDesc"); }
            set { vDesc = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#101 - vOutro - Outras despesas acessórias (TDec_1302Opc; opcional)</summary>
        [XmlIgnore]
        public decimal? vOutro { get; set; }

        /// <summary>Proxy de serialização de <see cref="vOutro"/>.</summary>
        [XmlElement("vOutro")]
        public string ProxyvOutro
        {
            get { return FormatacaoDecimal.Formatar(vOutro, 2, 2, "vOutro"); }
            set { vOutro = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#102 - vProd - Valor total do item (TDec_1302_1308; desconsiderados IBS e CBS conforme NT 2026.004)</summary>
        [XmlIgnore]
        public decimal vProd { get; set; }

        /// <summary>Proxy de serialização de <see cref="vProd"/>.</summary>
        [XmlElement("vProd")]
        public string ProxyvProd
        {
            get { return FormatacaoDecimal.Formatar(vProd, 2, 8, "vProd"); }
            set { vProd = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>vItemLiq - Valor unitário do item sem tributos (TDec_1302_1308; sequência XML opcional com vProdLiq; não informar em itens de dedução, devolução ou indSemCST; NT 2026.004 v1.02, sem nº no MOC)</summary>
        [XmlIgnore]
        public decimal? vItemLiq { get; set; }

        /// <summary>Proxy de serialização de <see cref="vItemLiq"/>.</summary>
        [XmlElement("vItemLiq")]
        public string ProxyvItemLiq
        {
            get { return FormatacaoDecimal.Formatar(vItemLiq, 2, 8, "vItemLiq"); }
            set { vItemLiq = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vProdLiq - Valor líquido total do item sem tributos (TDec_1302_1308; vProdLiq = vItemLiq x qFaturada; obrigatório junto com vItemLiq; NT 2026.004 v1.02, sem nº no MOC)</summary>
        [XmlIgnore]
        public decimal? vProdLiq { get; set; }

        /// <summary>Proxy de serialização de <see cref="vProdLiq"/>.</summary>
        [XmlElement("vProdLiq")]
        public string ProxyvProdLiq
        {
            get { return FormatacaoDecimal.Formatar(vProdLiq, 2, 8, "vProdLiq"); }
            set { vProdLiq = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#103 - dExpiracao - Data de expiração de crédito (AAAA-MM-DD; opcional)</summary>
        [XmlIgnore]
        public DateTime? dExpiracao { get; set; }

        /// <summary>Proxy de serialização de <see cref="dExpiracao"/>.</summary>
        [XmlElement("dExpiracao")]
        public string ProxydExpiracao
        {
            get { return dExpiracao.HasValue ? dExpiracao.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : null; }
            set { dExpiracao = string.IsNullOrWhiteSpace(value) ? (DateTime?)null : DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        }

        /// <summary>#104 - indDevolucao - Indicador de devolução do valor do item (opcional)</summary>
        [XmlElement("indDevolucao")]
        public IndicadorSimNFCom? indDevolucao { get; set; }

        /// <summary>Indica ao XmlSerializer se <see cref="indDevolucao"/> deve ser serializado.</summary>
        public bool indDevolucaoSpecified { get { return indDevolucao.HasValue; } }

        /// <summary>CNPJCobrTerc - CNPJ de cobrança de terceiro, informar para item com cClass do grupo 110 - Cobrança de terceiros (opcional; NT 2026.002 v1.01a seção 4, sem nº no MOC)</summary>
        [XmlElement("CNPJCobrTerc")]
        public string CNPJCobrTerc { get; set; }

        /// <summary>#1 (NT 2026.002 v1.01a, seção 9) - gPagAntecipado - Grupo de antecipação de pagamento (opcional; apenas quando tpPagAnt=3) (ver <see cref="GPagAntecipado"/>)</summary>
        [XmlElement("gPagAntecipado")]
        public GPagAntecipado gPagAntecipado { get; set; }
    }
}
