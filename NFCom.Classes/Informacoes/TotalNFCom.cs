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
using NFCom.Classes.Formatacao;
using NFCom.Classes.Tributacao;

namespace NFCom.Classes.Informacoes
{
    /// <summary>#201 - total - Dados dos totais da NFCom.</summary>
    [Serializable]
    public class TotalNFCom
    {
        /// <summary>#202 - vProd - Valor Total dos produtos e serviços (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vProd { get; set; }

        /// <summary>Proxy de serialização de <see cref="vProd"/>.</summary>
        [XmlElement("vProd")]
        public string ProxyvProd
        {
            get { return FormatacaoDecimal.Formatar(vProd, 2, 2, "vProd"); }
            set { vProd = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>vProdLiq - Valor Total Líquido dos produtos e serviços sem tributos (TDec_1302; opcional; NT 2026.004 v1.02, sem nº no MOC)</summary>
        [XmlIgnore]
        public decimal? vProdLiq { get; set; }

        /// <summary>Proxy de serialização de <see cref="vProdLiq"/>.</summary>
        [XmlElement("vProdLiq")]
        public string ProxyvProdLiq
        {
            get { return FormatacaoDecimal.Formatar(vProdLiq, 2, 2, "vProdLiq"); }
            set { vProdLiq = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#203 - ICMSTot - Totais referentes ao ICMS (ver <see cref="ICMSTot"/>)</summary>
        [XmlElement("ICMSTot")]
        public ICMSTot ICMSTot { get; set; }

        /// <summary>#208 - vCOFINS - Valor da COFINS (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vCOFINS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vCOFINS"/>.</summary>
        [XmlElement("vCOFINS")]
        public string ProxyvCOFINS
        {
            get { return FormatacaoDecimal.Formatar(vCOFINS, 2, 2, "vCOFINS"); }
            set { vCOFINS = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#209 - vPIS - Valor do PIS (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vPIS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vPIS"/>.</summary>
        [XmlElement("vPIS")]
        public string ProxyvPIS
        {
            get { return FormatacaoDecimal.Formatar(vPIS, 2, 2, "vPIS"); }
            set { vPIS = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#210 - vFUNTTEL - Valor do FUNTTEL (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vFUNTTEL { get; set; }

        /// <summary>Proxy de serialização de <see cref="vFUNTTEL"/>.</summary>
        [XmlElement("vFUNTTEL")]
        public string ProxyvFUNTTEL
        {
            get { return FormatacaoDecimal.Formatar(vFUNTTEL, 2, 2, "vFUNTTEL"); }
            set { vFUNTTEL = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#211 - vFUST - Valor do FUST (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vFUST { get; set; }

        /// <summary>Proxy de serialização de <see cref="vFUST"/>.</summary>
        [XmlElement("vFUST")]
        public string ProxyvFUST
        {
            get { return FormatacaoDecimal.Formatar(vFUST, 2, 2, "vFUST"); }
            set { vFUST = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#212 - vRetTribTot - Total da retenção de tributos federais (ver <see cref="VRetTribTot"/>)</summary>
        [XmlElement("vRetTribTot")]
        public VRetTribTot vRetTribTot { get; set; }

        /// <summary>#217 - vDesc - Valor Total do Desconto (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vDesc { get; set; }

        /// <summary>Proxy de serialização de <see cref="vDesc"/>.</summary>
        [XmlElement("vDesc")]
        public string ProxyvDesc
        {
            get { return FormatacaoDecimal.Formatar(vDesc, 2, 2, "vDesc"); }
            set { vDesc = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#218 - vOutro - Outras Despesas acessórias (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vOutro { get; set; }

        /// <summary>Proxy de serialização de <see cref="vOutro"/>.</summary>
        [XmlElement("vOutro")]
        public string ProxyvOutro
        {
            get { return FormatacaoDecimal.Formatar(vOutro, 2, 2, "vOutro"); }
            set { vOutro = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#219 - vNF - Valor Total da NFCom (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vNF { get; set; }

        /// <summary>Proxy de serialização de <see cref="vNF"/>.</summary>
        [XmlElement("vNF")]
        public string ProxyvNF
        {
            get { return FormatacaoDecimal.Formatar(vNF, 2, 2, "vNF"); }
            set { vNF = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>IBSCBSTot - Totais de IBS e CBS (TIBSCBSTot; opcional; NT 2025.001 v1.14a seção 7, sem nº no MOC) (ver <see cref="IBSCBSTot"/>)</summary>
        [XmlElement("IBSCBSTot")]
        public IBSCBSTot IBSCBSTot { get; set; }

        /// <summary>#01 (NT 2025.001 v1.14a seção 9 / NT 2026.004 v1.02 seção 4) - vTotDFe - Valor total do documento fiscal: vNF + total do IBS + total da CBS (TDec_1302; opcional no XSD)</summary>
        [XmlIgnore]
        public decimal? vTotDFe { get; set; }

        /// <summary>Proxy de serialização de <see cref="vTotDFe"/>.</summary>
        [XmlElement("vTotDFe")]
        public string ProxyvTotDFe
        {
            get { return FormatacaoDecimal.Formatar(vTotDFe, 2, 2, "vTotDFe"); }
            set { vTotDFe = FormatacaoDecimal.LerOpcional(value); }
        }
    }
}
