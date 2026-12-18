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
using NF3e.Classes.Formatacao;
using NF3e.Classes.Tributacao;

namespace NF3e.Classes.Informacoes
{
    /// <summary>#253 - total - Grupo de valores totais da NF3e.</summary>
    [Serializable]
    public class TotalNF3e
    {
        /// <summary>#254 - vProd - Valor total dos produtos e serviços (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vProd { get; set; }

        /// <summary>Proxy de serialização de <see cref="vProd"/>.</summary>
        [XmlElement("vProd")]
        public string ProxyvProd
        {
            get { return FormatacaoDecimal.Formatar(vProd, 2, 2, "vProd"); }
            set { vProd = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>vProdLiq - Valor total dos itens sem tributos (opcional; NT 2026.004 v1.02, seção 2)</summary>
        [XmlIgnore]
        public decimal? vProdLiq { get; set; }

        /// <summary>Proxy de serialização de <see cref="vProdLiq"/>.</summary>
        [XmlElement("vProdLiq")]
        public string ProxyvProdLiq
        {
            get { return FormatacaoDecimal.Formatar(vProdLiq, 2, 2, "vProdLiq"); }
            set { vProdLiq = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#255 - ICMSTot - Totais referentes ao ICMS (ver <see cref="ICMSTotNF3e"/>)</summary>
        [XmlElement("ICMSTot")]
        public ICMSTotNF3e ICMSTot { get; set; }

        /// <summary>#263 - vRetTribTot - Totais da retenção de tributos federais (ver <see cref="VRetTribTotNF3e"/>)</summary>
        [XmlElement("vRetTribTot")]
        public VRetTribTotNF3e vRetTribTot { get; set; }

        /// <summary>#268 - vCOFINS - Valor da COFINS (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vCOFINS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vCOFINS"/>.</summary>
        [XmlElement("vCOFINS")]
        public string ProxyvCOFINS
        {
            get { return FormatacaoDecimal.Formatar(vCOFINS, 2, 2, "vCOFINS"); }
            set { vCOFINS = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#269 - vCOFINSEfet - Valor da COFINS efetiva (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vCOFINSEfet { get; set; }

        /// <summary>Proxy de serialização de <see cref="vCOFINSEfet"/>.</summary>
        [XmlElement("vCOFINSEfet")]
        public string ProxyvCOFINSEfet
        {
            get { return FormatacaoDecimal.Formatar(vCOFINSEfet, 2, 2, "vCOFINSEfet"); }
            set { vCOFINSEfet = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#270 - vPIS - Valor do PIS (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vPIS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vPIS"/>.</summary>
        [XmlElement("vPIS")]
        public string ProxyvPIS
        {
            get { return FormatacaoDecimal.Formatar(vPIS, 2, 2, "vPIS"); }
            set { vPIS = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#271 - vPISEfet - Valor do PIS efetivo (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vPISEfet { get; set; }

        /// <summary>Proxy de serialização de <see cref="vPISEfet"/>.</summary>
        [XmlElement("vPISEfet")]
        public string ProxyvPISEfet
        {
            get { return FormatacaoDecimal.Formatar(vPISEfet, 2, 2, "vPISEfet"); }
            set { vPISEfet = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#272 - vNF - Valor total da NF3e (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vNF { get; set; }

        /// <summary>Proxy de serialização de <see cref="vNF"/>.</summary>
        [XmlElement("vNF")]
        public string ProxyvNF
        {
            get { return FormatacaoDecimal.Formatar(vNF, 2, 2, "vNF"); }
            set { vNF = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>IBSCBSTot - Totais do IBS e da CBS (TIBSCBSTot; opcional; NT 2025.001 v1.14a, seção 7) (ver <see cref="IBSCBSTot"/>)</summary>
        [XmlElement("IBSCBSTot")]
        public IBSCBSTot IBSCBSTot { get; set; }

        /// <summary>vTotDFe - Valor total do DF-e: vNF + vIBS + vCBS, exceto em 2026 quando é igual a vNF (opcional; NT 2025.001 v1.14a, seção 9; NT 2026.004 v1.02, seção 4)</summary>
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
