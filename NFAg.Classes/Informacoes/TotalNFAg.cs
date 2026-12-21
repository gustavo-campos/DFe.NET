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
using NFAg.Classes.Formatacao;
using NFAg.Classes.Tributacao;

namespace NFAg.Classes.Informacoes
{
    /// <summary>#217 - total - Dados dos totais da NFAg (MOC Anexo I 1.00l, §3; vProdLiq e vTotDFe pela NT 2026.004 v1.02, seções 2 e 4).</summary>
    /// <remarks>A biblioteca não soma valores. A SEFAZ valida vTotDFe = vNF + vIBS + vCBS (em 2026, vTotDFe = vNF; no faturamento agregador, a soma de gAgregadora/vTotDFe dos itens), regra 365 da NT 2026.004 v1.02, seção 4.</remarks>
    [Serializable]
    public class TotalNFAg
    {
        /// <summary>vProd - Valor total dos produtos e serviços (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vProd { get; set; }

        /// <summary>Proxy de serialização de <see cref="vProd"/>.</summary>
        [XmlElement("vProd")]
        public string ProxyvProd
        {
            get { return FormatacaoDecimal.Formatar(vProd, 2, 2, "vProd"); }
            set { vProd = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>vProdLiq - Valor total líquido dos produtos e serviços sem tributos (TDec_1302; opcional; NT 2026.004 v1.02, seção 2)</summary>
        [XmlIgnore]
        public decimal? vProdLiq { get; set; }

        /// <summary>Proxy de serialização de <see cref="vProdLiq"/>.</summary>
        [XmlElement("vProdLiq")]
        public string ProxyvProdLiq
        {
            get { return FormatacaoDecimal.Formatar(vProdLiq, 2, 2, "vProdLiq"); }
            set { vProdLiq = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#219 - vRetTribTot - Total da retenção de tributos federais (ver <see cref="VRetTribTotNFAg"/>)</summary>
        [XmlElement("vRetTribTot")]
        public VRetTribTotNFAg vRetTribTot { get; set; }

        /// <summary>#224 - vCOFINS - Valor da COFINS (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vCOFINS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vCOFINS"/>.</summary>
        [XmlElement("vCOFINS")]
        public string ProxyvCOFINS
        {
            get { return FormatacaoDecimal.Formatar(vCOFINS, 2, 2, "vCOFINS"); }
            set { vCOFINS = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#225 - vPIS - Valor do PIS (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vPIS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vPIS"/>.</summary>
        [XmlElement("vPIS")]
        public string ProxyvPIS
        {
            get { return FormatacaoDecimal.Formatar(vPIS, 2, 2, "vPIS"); }
            set { vPIS = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#226 - vTFS - Valor da TFS (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vTFS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vTFS"/>.</summary>
        [XmlElement("vTFS")]
        public string ProxyvTFS
        {
            get { return FormatacaoDecimal.Formatar(vTFS, 2, 2, "vTFS"); }
            set { vTFS = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#227 - vTFU - Valor da TFU (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vTFU { get; set; }

        /// <summary>Proxy de serialização de <see cref="vTFU"/>.</summary>
        [XmlElement("vTFU")]
        public string ProxyvTFU
        {
            get { return FormatacaoDecimal.Formatar(vTFU, 2, 2, "vTFU"); }
            set { vTFU = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#228 - vNF - Valor total da NFAg (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vNF { get; set; }

        /// <summary>Proxy de serialização de <see cref="vNF"/>.</summary>
        [XmlElement("vNF")]
        public string ProxyvNF
        {
            get { return FormatacaoDecimal.Formatar(vNF, 2, 2, "vNF"); }
            set { vNF = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#229 - IBSCBSTot - Totais do IBS e da CBS (TIBSCBSTot) (ver <see cref="IBSCBSTot"/>)</summary>
        [XmlElement("IBSCBSTot")]
        public IBSCBSTot IBSCBSTot { get; set; }

        /// <summary>vTotDFe - Valor total do documento fiscal: vNF + IBS + CBS (TDec_1302; NT 2026.004 v1.02, seção 4)</summary>
        [XmlIgnore]
        public decimal vTotDFe { get; set; }

        /// <summary>Proxy de serialização de <see cref="vTotDFe"/>.</summary>
        [XmlElement("vTotDFe")]
        public string ProxyvTotDFe
        {
            get { return FormatacaoDecimal.Formatar(vTotDFe, 2, 2, "vTotDFe"); }
            set { vTotDFe = FormatacaoDecimal.Ler(value); }
        }
    }
}
