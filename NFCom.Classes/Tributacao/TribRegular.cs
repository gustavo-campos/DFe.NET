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

namespace NFCom.Classes.Tributacao
{
    /// <summary>#46 (NT 2026.002 v1.01a seção 5) - gTribRegular - Tipo Tributação Regular (TTribRegular do DFeTiposBasicos).</summary>
    [Serializable]
    public class TribRegular
    {
        /// <summary>#47 (NT 2026.002 v1.01a seção 5) - CSTReg - Código da Situação Tributária caso não cumprida a condição resolutória/suspensiva (3 dígitos)</summary>
        [XmlElement("CSTReg")]
        public string CSTReg { get; set; }

        /// <summary>#48 (NT 2026.002 v1.01a seção 5) - cClassTribReg - Código de Classificação Tributária caso não cumprida a condição resolutória/suspensiva (6 dígitos)</summary>
        [XmlElement("cClassTribReg")]
        public string cClassTribReg { get; set; }

        /// <summary>#49 (NT 2026.002 v1.01a seção 5) - pAliqEfetRegIBSUF - Alíquota efetiva da UF caso não cumprida a condição resolutória/suspensiva (TDec_0302_04RTC)</summary>
        [XmlIgnore]
        public decimal pAliqEfetRegIBSUF { get; set; }

        /// <summary>Proxy de serialização de <see cref="pAliqEfetRegIBSUF"/>.</summary>
        [XmlElement("pAliqEfetRegIBSUF")]
        public string ProxypAliqEfetRegIBSUF
        {
            get { return FormatacaoDecimal.Formatar(pAliqEfetRegIBSUF, 2, 4, "pAliqEfetRegIBSUF"); }
            set { pAliqEfetRegIBSUF = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#50 (NT 2026.002 v1.01a seção 5) - vTribRegIBSUF - Valor do tributo da UF caso não cumprida a condição resolutória/suspensiva (TDec1302RTC)</summary>
        [XmlIgnore]
        public decimal vTribRegIBSUF { get; set; }

        /// <summary>Proxy de serialização de <see cref="vTribRegIBSUF"/>.</summary>
        [XmlElement("vTribRegIBSUF")]
        public string ProxyvTribRegIBSUF
        {
            get { return FormatacaoDecimal.Formatar(vTribRegIBSUF, 2, 2, "vTribRegIBSUF"); }
            set { vTribRegIBSUF = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#51 (NT 2026.002 v1.01a seção 5) - pAliqEfetRegIBSMun - Alíquota efetiva do município caso não cumprida a condição resolutória/suspensiva (TDec_0302_04RTC)</summary>
        [XmlIgnore]
        public decimal pAliqEfetRegIBSMun { get; set; }

        /// <summary>Proxy de serialização de <see cref="pAliqEfetRegIBSMun"/>.</summary>
        [XmlElement("pAliqEfetRegIBSMun")]
        public string ProxypAliqEfetRegIBSMun
        {
            get { return FormatacaoDecimal.Formatar(pAliqEfetRegIBSMun, 2, 4, "pAliqEfetRegIBSMun"); }
            set { pAliqEfetRegIBSMun = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#52 (NT 2026.002 v1.01a seção 5) - vTribRegIBSMun - Valor do tributo do município caso não cumprida a condição resolutória/suspensiva (TDec1302RTC)</summary>
        [XmlIgnore]
        public decimal vTribRegIBSMun { get; set; }

        /// <summary>Proxy de serialização de <see cref="vTribRegIBSMun"/>.</summary>
        [XmlElement("vTribRegIBSMun")]
        public string ProxyvTribRegIBSMun
        {
            get { return FormatacaoDecimal.Formatar(vTribRegIBSMun, 2, 2, "vTribRegIBSMun"); }
            set { vTribRegIBSMun = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#53 (NT 2026.002 v1.01a seção 5) - pAliqEfetRegCBS - Alíquota efetiva da CBS caso não cumprida a condição resolutória/suspensiva (TDec_0302_04RTC)</summary>
        [XmlIgnore]
        public decimal pAliqEfetRegCBS { get; set; }

        /// <summary>Proxy de serialização de <see cref="pAliqEfetRegCBS"/>.</summary>
        [XmlElement("pAliqEfetRegCBS")]
        public string ProxypAliqEfetRegCBS
        {
            get { return FormatacaoDecimal.Formatar(pAliqEfetRegCBS, 2, 4, "pAliqEfetRegCBS"); }
            set { pAliqEfetRegCBS = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#54 (NT 2026.002 v1.01a seção 5) - vTribRegCBS - Valor do tributo CBS caso não cumprida a condição resolutória/suspensiva (TDec1302RTC)</summary>
        [XmlIgnore]
        public decimal vTribRegCBS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vTribRegCBS"/>.</summary>
        [XmlElement("vTribRegCBS")]
        public string ProxyvTribRegCBS
        {
            get { return FormatacaoDecimal.Formatar(vTribRegCBS, 2, 2, "vTribRegCBS"); }
            set { vTribRegCBS = FormatacaoDecimal.Ler(value); }
        }
    }
}
