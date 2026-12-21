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
using NF3e.Classes.Flags;
using NF3e.Classes.Formatacao;

namespace NF3e.Classes.Informacoes
{
    /// <summary>#113 - detItemAnt - Detalhamento do item da NF3e anterior a ser ajustado.</summary>
    [Serializable]
    public class DetItemAnt
    {
        /// <summary>#114 - nItemAnt - Número do item da NF3e anterior</summary>
        [XmlAttribute("nItemAnt")]
        public string nItemAnt { get; set; }

        /// <summary>#115 - vItem - Valor unitário do item (TDec_1302_1310)</summary>
        [XmlIgnore]
        public decimal vItem { get; set; }

        /// <summary>Proxy de serialização de <see cref="vItem"/>.</summary>
        [XmlElement("vItem")]
        public string ProxyvItem
        {
            get { return FormatacaoDecimal.Formatar(vItem, 2, 10, "vItem"); }
            set { vItem = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#116 - qFaturada - Quantidade faturada (TDec_1100_1104)</summary>
        [XmlIgnore]
        public decimal qFaturada { get; set; }

        /// <summary>Proxy de serialização de <see cref="qFaturada"/>.</summary>
        [XmlElement("qFaturada")]
        public string ProxyqFaturada
        {
            get { return FormatacaoDecimal.Formatar(qFaturada, 2, 4, "qFaturada"); }
            set { qFaturada = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#117 - vProd - Valor total do item (TDec_1302_1310)</summary>
        [XmlIgnore]
        public decimal vProd { get; set; }

        /// <summary>Proxy de serialização de <see cref="vProd"/>.</summary>
        [XmlElement("vProd")]
        public string ProxyvProd
        {
            get { return FormatacaoDecimal.Formatar(vProd, 2, 10, "vProd"); }
            set { vProd = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#118 - cClass - Código de classificação do item (7 dígitos)</summary>
        [XmlElement("cClass")]
        public string cClass { get; set; }

        /// <summary>#119 - vBC - Valor da BC do ICMS (opcional)</summary>
        [XmlIgnore]
        public decimal? vBC { get; set; }

        /// <summary>Proxy de serialização de <see cref="vBC"/>.</summary>
        [XmlElement("vBC")]
        public string ProxyvBC
        {
            get { return FormatacaoDecimal.Formatar(vBC, 2, 2, "vBC"); }
            set { vBC = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#120 - pICMS - Alíquota do ICMS (opcional)</summary>
        [XmlIgnore]
        public decimal? pICMS { get; set; }

        /// <summary>Proxy de serialização de <see cref="pICMS"/>.</summary>
        [XmlElement("pICMS")]
        public string ProxypICMS
        {
            get { return FormatacaoDecimal.Formatar(pICMS, 2, 2, "pICMS"); }
            set { pICMS = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#121 - vICMS - Valor do ICMS (opcional)</summary>
        [XmlIgnore]
        public decimal? vICMS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vICMS"/>.</summary>
        [XmlElement("vICMS")]
        public string ProxyvICMS
        {
            get { return FormatacaoDecimal.Formatar(vICMS, 2, 2, "vICMS"); }
            set { vICMS = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vFCP - Valor do FCP (opcional)</summary>
        [XmlIgnore]
        public decimal? vFCP { get; set; }

        /// <summary>Proxy de serialização de <see cref="vFCP"/>.</summary>
        [XmlElement("vFCP")]
        public string ProxyvFCP
        {
            get { return FormatacaoDecimal.Formatar(vFCP, 2, 2, "vFCP"); }
            set { vFCP = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vBCST - Valor da BC do ICMS ST (opcional)</summary>
        [XmlIgnore]
        public decimal? vBCST { get; set; }

        /// <summary>Proxy de serialização de <see cref="vBCST"/>.</summary>
        [XmlElement("vBCST")]
        public string ProxyvBCST
        {
            get { return FormatacaoDecimal.Formatar(vBCST, 2, 2, "vBCST"); }
            set { vBCST = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vICMSST - Valor do ICMS ST (opcional)</summary>
        [XmlIgnore]
        public decimal? vICMSST { get; set; }

        /// <summary>Proxy de serialização de <see cref="vICMSST"/>.</summary>
        [XmlElement("vICMSST")]
        public string ProxyvICMSST
        {
            get { return FormatacaoDecimal.Formatar(vICMSST, 2, 2, "vICMSST"); }
            set { vICMSST = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#122 - vFCPST - Valor do FCP ST (opcional)</summary>
        [XmlIgnore]
        public decimal? vFCPST { get; set; }

        /// <summary>Proxy de serialização de <see cref="vFCPST"/>.</summary>
        [XmlElement("vFCPST")]
        public string ProxyvFCPST
        {
            get { return FormatacaoDecimal.Formatar(vFCPST, 2, 2, "vFCPST"); }
            set { vFCPST = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vPIS - Valor do PIS (opcional)</summary>
        [XmlIgnore]
        public decimal? vPIS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vPIS"/>.</summary>
        [XmlElement("vPIS")]
        public string ProxyvPIS
        {
            get { return FormatacaoDecimal.Formatar(vPIS, 2, 2, "vPIS"); }
            set { vPIS = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#123 - vPISEfet - Valor do PIS efetivo (opcional)</summary>
        [XmlIgnore]
        public decimal? vPISEfet { get; set; }

        /// <summary>Proxy de serialização de <see cref="vPISEfet"/>.</summary>
        [XmlElement("vPISEfet")]
        public string ProxyvPISEfet
        {
            get { return FormatacaoDecimal.Formatar(vPISEfet, 2, 2, "vPISEfet"); }
            set { vPISEfet = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vCOFINS - Valor da COFINS (opcional)</summary>
        [XmlIgnore]
        public decimal? vCOFINS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vCOFINS"/>.</summary>
        [XmlElement("vCOFINS")]
        public string ProxyvCOFINS
        {
            get { return FormatacaoDecimal.Formatar(vCOFINS, 2, 2, "vCOFINS"); }
            set { vCOFINS = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vCOFINSEfet - Valor da COFINS efetiva (opcional)</summary>
        [XmlIgnore]
        public decimal? vCOFINSEfet { get; set; }

        /// <summary>Proxy de serialização de <see cref="vCOFINSEfet"/>.</summary>
        [XmlElement("vCOFINSEfet")]
        public string ProxyvCOFINSEfet
        {
            get { return FormatacaoDecimal.Formatar(vCOFINSEfet, 2, 2, "vCOFINSEfet"); }
            set { vCOFINSEfet = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>retTrib - Grupo de retenção de tributos federais (opcional) (ver <see cref="RetTribNF3e"/>)</summary>
        [XmlElement("retTrib")]
        public RetTribNF3e retTrib { get; set; }

        /// <summary>indDevolucao - Indicador de devolução do valor do item (opcional)</summary>
        [XmlElement("indDevolucao")]
        public IndicadorSimNF3e? indDevolucao { get; set; }

        /// <summary>Indica ao XmlSerializer se <see cref="indDevolucao"/> deve ser serializado.</summary>
        public bool indDevolucaoSpecified { get { return indDevolucao.HasValue; } }
    }
}
