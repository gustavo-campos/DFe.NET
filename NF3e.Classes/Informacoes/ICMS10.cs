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
    /// <summary>#180 - ICMS10 - Tributação com cobrança do ICMS por substituição tributária.</summary>
    [Serializable]
    public class ICMS10
    {
        /// <summary>Cria a instância de <see cref="ICMS10"/> com CST = 10.</summary>
        public ICMS10()
        {
            CST = SituacaoTributariaICMSNF3e.Cst10;
        }

        /// <summary>#181 - CST - Classificação tributária: 10</summary>
        [XmlElement("CST")]
        public SituacaoTributariaICMSNF3e CST { get; set; }

        /// <summary>#182 - vBCST - Valor da BC do ICMS ST (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vBCST { get; set; }

        /// <summary>Proxy de serialização de <see cref="vBCST"/>.</summary>
        [XmlElement("vBCST")]
        public string ProxyvBCST
        {
            get { return FormatacaoDecimal.Formatar(vBCST, 2, 2, "vBCST"); }
            set { vBCST = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#183 - pICMSST - Alíquota do ICMS ST (TDec_0302)</summary>
        [XmlIgnore]
        public decimal pICMSST { get; set; }

        /// <summary>Proxy de serialização de <see cref="pICMSST"/>.</summary>
        [XmlElement("pICMSST")]
        public string ProxypICMSST
        {
            get { return FormatacaoDecimal.Formatar(pICMSST, 2, 2, "pICMSST"); }
            set { pICMSST = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#184 - vICMSST - Valor do ICMS ST (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vICMSST { get; set; }

        /// <summary>Proxy de serialização de <see cref="vICMSST"/>.</summary>
        [XmlElement("vICMSST")]
        public string ProxyvICMSST
        {
            get { return FormatacaoDecimal.Formatar(vICMSST, 2, 2, "vICMSST"); }
            set { vICMSST = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#185 - pFCPST - Percentual do FCP ST (TDec_0302a04Opc; sequência opcional com vFCPST)</summary>
        [XmlIgnore]
        public decimal? pFCPST { get; set; }

        /// <summary>Proxy de serialização de <see cref="pFCPST"/>.</summary>
        [XmlElement("pFCPST")]
        public string ProxypFCPST
        {
            get { return FormatacaoDecimal.Formatar(pFCPST, 2, 4, "pFCPST"); }
            set { pFCPST = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#186 - vFCPST - Valor do FCP ST (TDec_1302)</summary>
        [XmlIgnore]
        public decimal? vFCPST { get; set; }

        /// <summary>Proxy de serialização de <see cref="vFCPST"/>.</summary>
        [XmlElement("vFCPST")]
        public string ProxyvFCPST
        {
            get { return FormatacaoDecimal.Formatar(vFCPST, 2, 2, "vFCPST"); }
            set { vFCPST = FormatacaoDecimal.LerOpcional(value); }
        }
    }
}
