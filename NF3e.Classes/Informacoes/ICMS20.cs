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
    /// <summary>#187 - ICMS20 - Tributação com redução de base de cálculo.</summary>
    [Serializable]
    public class ICMS20
    {
        /// <summary>Cria a instância de <see cref="ICMS20"/> com CST = 20.</summary>
        public ICMS20()
        {
            CST = SituacaoTributariaICMSNF3e.Cst20;
        }

        /// <summary>#188 - CST - Classificação tributária: 20</summary>
        [XmlElement("CST")]
        public SituacaoTributariaICMSNF3e CST { get; set; }

        /// <summary>#189 - pRedBC - Percentual de redução da BC (TDec_0302Opc)</summary>
        [XmlIgnore]
        public decimal pRedBC { get; set; }

        /// <summary>Proxy de serialização de <see cref="pRedBC"/>.</summary>
        [XmlElement("pRedBC")]
        public string ProxypRedBC
        {
            get { return FormatacaoDecimal.Formatar(pRedBC, 2, 2, "pRedBC"); }
            set { pRedBC = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#190 - vBC - Valor da BC do ICMS (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vBC { get; set; }

        /// <summary>Proxy de serialização de <see cref="vBC"/>.</summary>
        [XmlElement("vBC")]
        public string ProxyvBC
        {
            get { return FormatacaoDecimal.Formatar(vBC, 2, 2, "vBC"); }
            set { vBC = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#191 - pICMS - Alíquota do ICMS (TDec_0302)</summary>
        [XmlIgnore]
        public decimal pICMS { get; set; }

        /// <summary>Proxy de serialização de <see cref="pICMS"/>.</summary>
        [XmlElement("pICMS")]
        public string ProxypICMS
        {
            get { return FormatacaoDecimal.Formatar(pICMS, 2, 2, "pICMS"); }
            set { pICMS = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#192 - vICMS - Valor do ICMS (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vICMS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vICMS"/>.</summary>
        [XmlElement("vICMS")]
        public string ProxyvICMS
        {
            get { return FormatacaoDecimal.Formatar(vICMS, 2, 2, "vICMS"); }
            set { vICMS = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#193 - vICMSDeson - Valor do ICMS desonerado (sequência opcional com cBenef)</summary>
        [XmlIgnore]
        public decimal? vICMSDeson { get; set; }

        /// <summary>Proxy de serialização de <see cref="vICMSDeson"/>.</summary>
        [XmlElement("vICMSDeson")]
        public string ProxyvICMSDeson
        {
            get { return FormatacaoDecimal.Formatar(vICMSDeson, 2, 2, "vICMSDeson"); }
            set { vICMSDeson = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#194 - cBenef - Código de benefício fiscal na UF (sequência opcional com vICMSDeson)</summary>
        [XmlElement("cBenef")]
        public string cBenef { get; set; }

        /// <summary>#195 - pFCP - Percentual do FCP (TDec_0302a04Opc; sequência opcional com vFCP)</summary>
        [XmlIgnore]
        public decimal? pFCP { get; set; }

        /// <summary>Proxy de serialização de <see cref="pFCP"/>.</summary>
        [XmlElement("pFCP")]
        public string ProxypFCP
        {
            get { return FormatacaoDecimal.Formatar(pFCP, 2, 4, "pFCP"); }
            set { pFCP = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#196 - vFCP - Valor do FCP (TDec_1302)</summary>
        [XmlIgnore]
        public decimal? vFCP { get; set; }

        /// <summary>Proxy de serialização de <see cref="vFCP"/>.</summary>
        [XmlElement("vFCP")]
        public string ProxyvFCP
        {
            get { return FormatacaoDecimal.Formatar(vFCP, 2, 2, "vFCP"); }
            set { vFCP = FormatacaoDecimal.LerOpcional(value); }
        }
    }
}
