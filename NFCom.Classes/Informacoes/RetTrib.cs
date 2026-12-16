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

namespace NFCom.Classes.Informacoes
{
    /// <summary>#173 - retTrib - Grupo de informações de retenção de tributos federais.</summary>
    [Serializable]
    public class RetTrib
    {
        /// <summary>#174 - vRetPIS - Valor do PIS retido (TDec_1302_1308)</summary>
        [XmlIgnore]
        public decimal vRetPIS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vRetPIS"/>.</summary>
        [XmlElement("vRetPIS")]
        public string ProxyvRetPIS
        {
            get { return FormatacaoDecimal.Formatar(vRetPIS, 2, 8, "vRetPIS"); }
            set { vRetPIS = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#175 - vRetCofins - Valor da COFINS retida (TDec_1302_1308)</summary>
        [XmlIgnore]
        public decimal vRetCofins { get; set; }

        /// <summary>Proxy de serialização de <see cref="vRetCofins"/>.</summary>
        [XmlElement("vRetCofins")]
        public string ProxyvRetCofins
        {
            get { return FormatacaoDecimal.Formatar(vRetCofins, 2, 8, "vRetCofins"); }
            set { vRetCofins = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#176 - vRetCSLL - Valor da CSLL retida (TDec_1302_1308)</summary>
        [XmlIgnore]
        public decimal vRetCSLL { get; set; }

        /// <summary>Proxy de serialização de <see cref="vRetCSLL"/>.</summary>
        [XmlElement("vRetCSLL")]
        public string ProxyvRetCSLL
        {
            get { return FormatacaoDecimal.Formatar(vRetCSLL, 2, 8, "vRetCSLL"); }
            set { vRetCSLL = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#177 - vBCIRRF - Base de cálculo do IRRF (TDec_1302_1308)</summary>
        [XmlIgnore]
        public decimal vBCIRRF { get; set; }

        /// <summary>Proxy de serialização de <see cref="vBCIRRF"/>.</summary>
        [XmlElement("vBCIRRF")]
        public string ProxyvBCIRRF
        {
            get { return FormatacaoDecimal.Formatar(vBCIRRF, 2, 8, "vBCIRRF"); }
            set { vBCIRRF = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#178 - vIRRF - Valor do IRRF retido (TDec_1302_1308)</summary>
        [XmlIgnore]
        public decimal vIRRF { get; set; }

        /// <summary>Proxy de serialização de <see cref="vIRRF"/>.</summary>
        [XmlElement("vIRRF")]
        public string ProxyvIRRF
        {
            get { return FormatacaoDecimal.Formatar(vIRRF, 2, 8, "vIRRF"); }
            set { vIRRF = FormatacaoDecimal.Ler(value); }
        }
    }
}
