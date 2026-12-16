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
    /// <summary>#55 (NT 2026.002 v1.01a seção 5) - gTribCompraGov - Tipo Tributação Compra Governamental (TTribCompraGov do DFeTiposBasicos).</summary>
    [Serializable]
    public class TribCompraGov
    {
        /// <summary>#56 (NT 2026.002 v1.01a seção 5) - pAliqIBSUF - Alíquota do IBS da UF utilizada (TDec_0302_04RTC)</summary>
        [XmlIgnore]
        public decimal pAliqIBSUF { get; set; }

        /// <summary>Proxy de serialização de <see cref="pAliqIBSUF"/>.</summary>
        [XmlElement("pAliqIBSUF")]
        public string ProxypAliqIBSUF
        {
            get { return FormatacaoDecimal.Formatar(pAliqIBSUF, 2, 4, "pAliqIBSUF"); }
            set { pAliqIBSUF = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#57 (NT 2026.002 v1.01a seção 5) - vTribIBSUF - Valor que seria devido à UF, sem aplicação do art. 473 da LC 214/2025 (TDec1302RTC)</summary>
        [XmlIgnore]
        public decimal vTribIBSUF { get; set; }

        /// <summary>Proxy de serialização de <see cref="vTribIBSUF"/>.</summary>
        [XmlElement("vTribIBSUF")]
        public string ProxyvTribIBSUF
        {
            get { return FormatacaoDecimal.Formatar(vTribIBSUF, 2, 2, "vTribIBSUF"); }
            set { vTribIBSUF = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#58 (NT 2026.002 v1.01a seção 5) - pAliqIBSMun - Alíquota do IBS do município utilizada (TDec_0302_04RTC)</summary>
        [XmlIgnore]
        public decimal pAliqIBSMun { get; set; }

        /// <summary>Proxy de serialização de <see cref="pAliqIBSMun"/>.</summary>
        [XmlElement("pAliqIBSMun")]
        public string ProxypAliqIBSMun
        {
            get { return FormatacaoDecimal.Formatar(pAliqIBSMun, 2, 4, "pAliqIBSMun"); }
            set { pAliqIBSMun = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#59 (NT 2026.002 v1.01a seção 5) - vTribIBSMun - Valor que seria devido ao município, sem aplicação do art. 473 da LC 214/2025 (TDec1302RTC)</summary>
        [XmlIgnore]
        public decimal vTribIBSMun { get; set; }

        /// <summary>Proxy de serialização de <see cref="vTribIBSMun"/>.</summary>
        [XmlElement("vTribIBSMun")]
        public string ProxyvTribIBSMun
        {
            get { return FormatacaoDecimal.Formatar(vTribIBSMun, 2, 2, "vTribIBSMun"); }
            set { vTribIBSMun = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#60 (NT 2026.002 v1.01a seção 5) - pAliqCBS - Alíquota da CBS utilizada (TDec_0302_04RTC)</summary>
        [XmlIgnore]
        public decimal pAliqCBS { get; set; }

        /// <summary>Proxy de serialização de <see cref="pAliqCBS"/>.</summary>
        [XmlElement("pAliqCBS")]
        public string ProxypAliqCBS
        {
            get { return FormatacaoDecimal.Formatar(pAliqCBS, 2, 4, "pAliqCBS"); }
            set { pAliqCBS = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#61 (NT 2026.002 v1.01a seção 5) - vTribCBS - Valor que seria devido à CBS, sem aplicação do art. 473 da LC 214/2025 (TDec1302RTC)</summary>
        [XmlIgnore]
        public decimal vTribCBS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vTribCBS"/>.</summary>
        [XmlElement("vTribCBS")]
        public string ProxyvTribCBS
        {
            get { return FormatacaoDecimal.Formatar(vTribCBS, 2, 2, "vTribCBS"); }
            set { vTribCBS = FormatacaoDecimal.Ler(value); }
        }
    }
}
