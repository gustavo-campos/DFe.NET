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

namespace NF3e.Classes.Informacoes
{
    /// <summary>#255 - ICMSTot - Totais referentes ao ICMS.</summary>
    [Serializable]
    public class ICMSTotNF3e
    {
        /// <summary>#256 - vBC - Base de cálculo do ICMS</summary>
        [XmlIgnore]
        public decimal vBC { get; set; }

        /// <summary>Proxy de serialização de <see cref="vBC"/>.</summary>
        [XmlElement("vBC")]
        public string ProxyvBC
        {
            get { return FormatacaoDecimal.Formatar(vBC, 2, 2, "vBC"); }
            set { vBC = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#257 - vICMS - Valor total do ICMS</summary>
        [XmlIgnore]
        public decimal vICMS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vICMS"/>.</summary>
        [XmlElement("vICMS")]
        public string ProxyvICMS
        {
            get { return FormatacaoDecimal.Formatar(vICMS, 2, 2, "vICMS"); }
            set { vICMS = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#258 - vICMSDeson - Valor total do ICMS desonerado</summary>
        [XmlIgnore]
        public decimal vICMSDeson { get; set; }

        /// <summary>Proxy de serialização de <see cref="vICMSDeson"/>.</summary>
        [XmlElement("vICMSDeson")]
        public string ProxyvICMSDeson
        {
            get { return FormatacaoDecimal.Formatar(vICMSDeson, 2, 2, "vICMSDeson"); }
            set { vICMSDeson = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#259 - vFCP - Valor total do FCP</summary>
        [XmlIgnore]
        public decimal vFCP { get; set; }

        /// <summary>Proxy de serialização de <see cref="vFCP"/>.</summary>
        [XmlElement("vFCP")]
        public string ProxyvFCP
        {
            get { return FormatacaoDecimal.Formatar(vFCP, 2, 2, "vFCP"); }
            set { vFCP = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#260 - vBCST - Base de cálculo do ICMS ST</summary>
        [XmlIgnore]
        public decimal vBCST { get; set; }

        /// <summary>Proxy de serialização de <see cref="vBCST"/>.</summary>
        [XmlElement("vBCST")]
        public string ProxyvBCST
        {
            get { return FormatacaoDecimal.Formatar(vBCST, 2, 2, "vBCST"); }
            set { vBCST = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#261 - vST - Valor total do ICMS ST</summary>
        [XmlIgnore]
        public decimal vST { get; set; }

        /// <summary>Proxy de serialização de <see cref="vST"/>.</summary>
        [XmlElement("vST")]
        public string ProxyvST
        {
            get { return FormatacaoDecimal.Formatar(vST, 2, 2, "vST"); }
            set { vST = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#262 - vFCPST - Valor total do FCP ST</summary>
        [XmlIgnore]
        public decimal vFCPST { get; set; }

        /// <summary>Proxy de serialização de <see cref="vFCPST"/>.</summary>
        [XmlElement("vFCPST")]
        public string ProxyvFCPST
        {
            get { return FormatacaoDecimal.Formatar(vFCPST, 2, 2, "vFCPST"); }
            set { vFCPST = FormatacaoDecimal.Ler(value); }
        }
    }
}
