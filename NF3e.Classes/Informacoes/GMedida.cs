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
    /// <summary>#150 - gMedida - Grupo de informações da medida (TMedida).</summary>
    [Serializable]
    public class GMedida
    {
        /// <summary>#151 - tpGrMed - Tipo de grandeza medida</summary>
        [XmlElement("tpGrMed")]
        public GrandezaMedida tpGrMed { get; set; }

        /// <summary>#152 - cPosTarif - Código do posto tarifário</summary>
        [XmlElement("cPosTarif")]
        public PostoTarifarioCompleto cPosTarif { get; set; }

        /// <summary>#153 - uMed - Unidade de medida</summary>
        [XmlElement("uMed")]
        public UnidadeMedidaNF3e uMed { get; set; }

        /// <summary>#154 - vMedAnt - Leitura anterior (TDec_1302_1304)</summary>
        [XmlIgnore]
        public decimal vMedAnt { get; set; }

        /// <summary>Proxy de serialização de <see cref="vMedAnt"/>.</summary>
        [XmlElement("vMedAnt")]
        public string ProxyvMedAnt
        {
            get { return FormatacaoDecimal.Formatar(vMedAnt, 2, 4, "vMedAnt"); }
            set { vMedAnt = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#155 - vMedAtu - Leitura atual (TDec_1302_1304)</summary>
        [XmlIgnore]
        public decimal vMedAtu { get; set; }

        /// <summary>Proxy de serialização de <see cref="vMedAtu"/>.</summary>
        [XmlElement("vMedAtu")]
        public string ProxyvMedAtu
        {
            get { return FormatacaoDecimal.Formatar(vMedAtu, 2, 4, "vMedAtu"); }
            set { vMedAtu = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#156 - vConst - Fator multiplicador / constante do medidor (TDec_1302_1306)</summary>
        [XmlIgnore]
        public decimal vConst { get; set; }

        /// <summary>Proxy de serialização de <see cref="vConst"/>.</summary>
        [XmlElement("vConst")]
        public string ProxyvConst
        {
            get { return FormatacaoDecimal.Formatar(vConst, 2, 6, "vConst"); }
            set { vConst = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#157 - vMed - Valor medido (TDec_1302_1304)</summary>
        [XmlIgnore]
        public decimal vMed { get; set; }

        /// <summary>Proxy de serialização de <see cref="vMed"/>.</summary>
        [XmlElement("vMed")]
        public string ProxyvMed
        {
            get { return FormatacaoDecimal.Formatar(vMed, 2, 4, "vMed"); }
            set { vMed = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#158 - pPerdaTran - Percentual de perda de transformação (TDec_0302; sequência opcional com vMedPerdaTran)</summary>
        [XmlIgnore]
        public decimal? pPerdaTran { get; set; }

        /// <summary>Proxy de serialização de <see cref="pPerdaTran"/>.</summary>
        [XmlElement("pPerdaTran")]
        public string ProxypPerdaTran
        {
            get { return FormatacaoDecimal.Formatar(pPerdaTran, 2, 2, "pPerdaTran"); }
            set { pPerdaTran = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#159 - vMedPerdaTran - Valor medido com perda de transformação (TDec_1302_1304)</summary>
        [XmlIgnore]
        public decimal? vMedPerdaTran { get; set; }

        /// <summary>Proxy de serialização de <see cref="vMedPerdaTran"/>.</summary>
        [XmlElement("vMedPerdaTran")]
        public string ProxyvMedPerdaTran
        {
            get { return FormatacaoDecimal.Formatar(vMedPerdaTran, 2, 4, "vMedPerdaTran"); }
            set { vMedPerdaTran = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#160 - vMedPerdaTec - Valor medido com perda técnica (TDec_1302_1304; opcional)</summary>
        [XmlIgnore]
        public decimal? vMedPerdaTec { get; set; }

        /// <summary>Proxy de serialização de <see cref="vMedPerdaTec"/>.</summary>
        [XmlElement("vMedPerdaTec")]
        public string ProxyvMedPerdaTec
        {
            get { return FormatacaoDecimal.Formatar(vMedPerdaTec, 2, 4, "vMedPerdaTec"); }
            set { vMedPerdaTec = FormatacaoDecimal.LerOpcional(value); }
        }
    }
}
