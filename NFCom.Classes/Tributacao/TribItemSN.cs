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
using NFCom.Classes.Formatacao;

namespace NFCom.Classes.Tributacao
{
    /// <summary>gTribItemSN - Tipo Detalhamento dos Tributos do Simples Nacional por item (TTribItemSN do DFeTiposBasicos; #3 do evento evTribSN, NT 2026.005 v1.01 seção 8).</summary>
    [Serializable]
    public class TribItemSN
    {
        /// <summary>#4 (NT 2026.005 v1.01 seção 8) - nItem - Número do item (atributo; 1-990)</summary>
        [XmlAttribute("nItem")]
        public string nItem { get; set; }

        /// <summary>#5 (NT 2026.005 v1.01 seção 8) - vRBSNItem - Valor da receita bruta do Simples Nacional atribuída ao item (TDec1302RTC; a NT grafa "vRBSNitem", o XSD usa vRBSNItem)</summary>
        [XmlIgnore]
        public decimal vRBSNItem { get; set; }

        /// <summary>Proxy de serialização de <see cref="vRBSNItem"/>.</summary>
        [XmlElement("vRBSNItem")]
        public string ProxyvRBSNItem
        {
            get { return FormatacaoDecimal.Formatar(vRBSNItem, 2, 2, "vRBSNItem"); }
            set { vRBSNItem = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#6 (NT 2026.005 v1.01 seção 8) - tpRBSN - Tipo de Receita Bruta do Simples Nacional referente ao cClassTrib do item</summary>
        [XmlElement("tpRBSN")]
        public TipoReceitaBrutaSimplesNacional tpRBSN { get; set; }

        /// <summary>#7 (NT 2026.005 v1.01 seção 8) - pIBSSN - Alíquota aplicável de cálculo do IBS referente ao item (TDec_0302_04RTC; opcional)</summary>
        [XmlIgnore]
        public decimal? pIBSSN { get; set; }

        /// <summary>Proxy de serialização de <see cref="pIBSSN"/>.</summary>
        [XmlElement("pIBSSN")]
        public string ProxypIBSSN
        {
            get { return FormatacaoDecimal.Formatar(pIBSSN, 2, 4, "pIBSSN"); }
            set { pIBSSN = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#8 (NT 2026.005 v1.01 seção 8) - vIBSSN - Valor do IBS devido pelo Simples Nacional (TDec1302RTC; opcional)</summary>
        [XmlIgnore]
        public decimal? vIBSSN { get; set; }

        /// <summary>Proxy de serialização de <see cref="vIBSSN"/>.</summary>
        [XmlElement("vIBSSN")]
        public string ProxyvIBSSN
        {
            get { return FormatacaoDecimal.Formatar(vIBSSN, 2, 2, "vIBSSN"); }
            set { vIBSSN = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#9 (NT 2026.005 v1.01 seção 8) - pCBSSN - Alíquota aplicável de cálculo da CBS referente ao item (TDec_0302_04RTC; opcional)</summary>
        [XmlIgnore]
        public decimal? pCBSSN { get; set; }

        /// <summary>Proxy de serialização de <see cref="pCBSSN"/>.</summary>
        [XmlElement("pCBSSN")]
        public string ProxypCBSSN
        {
            get { return FormatacaoDecimal.Formatar(pCBSSN, 2, 4, "pCBSSN"); }
            set { pCBSSN = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#10 (NT 2026.005 v1.01 seção 8) - vCBSSN - Valor da CBS devida pelo Simples Nacional (TDec1302RTC; opcional)</summary>
        [XmlIgnore]
        public decimal? vCBSSN { get; set; }

        /// <summary>Proxy de serialização de <see cref="vCBSSN"/>.</summary>
        [XmlElement("vCBSSN")]
        public string ProxyvCBSSN
        {
            get { return FormatacaoDecimal.Formatar(vCBSSN, 2, 2, "vCBSSN"); }
            set { vCBSSN = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#11 (NT 2026.005 v1.01 seção 8) - vIBSPendSusp - Valor do IBS pendente ou suspenso referente ao item (TDec1302RTC; opcional)</summary>
        [XmlIgnore]
        public decimal? vIBSPendSusp { get; set; }

        /// <summary>Proxy de serialização de <see cref="vIBSPendSusp"/>.</summary>
        [XmlElement("vIBSPendSusp")]
        public string ProxyvIBSPendSusp
        {
            get { return FormatacaoDecimal.Formatar(vIBSPendSusp, 2, 2, "vIBSPendSusp"); }
            set { vIBSPendSusp = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#12 (NT 2026.005 v1.01 seção 8) - vCBSPendSusp - Valor da CBS pendente ou suspensa referente ao item (TDec1302RTC; opcional)</summary>
        [XmlIgnore]
        public decimal? vCBSPendSusp { get; set; }

        /// <summary>Proxy de serialização de <see cref="vCBSPendSusp"/>.</summary>
        [XmlElement("vCBSPendSusp")]
        public string ProxyvCBSPendSusp
        {
            get { return FormatacaoDecimal.Formatar(vCBSPendSusp, 2, 2, "vCBSPendSusp"); }
            set { vCBSPendSusp = FormatacaoDecimal.LerOpcional(value); }
        }
    }
}
