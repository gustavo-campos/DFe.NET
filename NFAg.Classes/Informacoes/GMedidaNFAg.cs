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
using NFAg.Classes.Flags;
using NFAg.Classes.Formatacao;

namespace NFAg.Classes.Informacoes
{
    /// <summary>#95 - gMedida - Grupo de medida (TMedidaAG; MOC Anexo I 1.00l, §3).</summary>
    /// <remarks>A biblioteca não calcula vMed: o valor informado é escrito como recebido (o MOC define vMed = (vMedAtu - vMedAnt) x vConst).</remarks>
    [Serializable]
    public class GMedidaNFAg
    {
        /// <summary>#96 - tpGrMed - Tipo de grandeza medida (TGrMedAG)</summary>
        [XmlElement("tpGrMed")]
        public TipoGrandezaMedidaNFAg tpGrMed { get; set; }

        /// <summary>#97 - nUnidConsumo - Número da unidade de consumo (15 caracteres; opcional)</summary>
        [XmlElement("nUnidConsumo")]
        public string nUnidConsumo { get; set; }

        /// <summary>#98 - vUnidConsumo - Volume por unidade de consumo em m³ (TDec_1302_1304; opcional)</summary>
        [XmlIgnore]
        public decimal? vUnidConsumo { get; set; }

        /// <summary>Proxy de serialização de <see cref="vUnidConsumo"/>.</summary>
        [XmlElement("vUnidConsumo")]
        public string ProxyvUnidConsumo
        {
            get { return FormatacaoDecimal.Formatar(vUnidConsumo, 2, 4, "vUnidConsumo"); }
            set { vUnidConsumo = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#99 - uMed - Unidade básica de medida: 1 - m³; 2 - Litros; 5 - Unidade; 6 - Tonelada</summary>
        [XmlElement("uMed")]
        public UnidadeMedidaItemNFAg uMed { get; set; }

        /// <summary>#100 - vMedAnt - Valor da medição (leitura) anterior (TDec_1302_1304)</summary>
        [XmlIgnore]
        public decimal vMedAnt { get; set; }

        /// <summary>Proxy de serialização de <see cref="vMedAnt"/>.</summary>
        [XmlElement("vMedAnt")]
        public string ProxyvMedAnt
        {
            get { return FormatacaoDecimal.Formatar(vMedAnt, 2, 4, "vMedAnt"); }
            set { vMedAnt = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#101 - vMedAtu - Valor da medição (leitura) atual (TDec_1302_1304)</summary>
        [XmlIgnore]
        public decimal vMedAtu { get; set; }

        /// <summary>Proxy de serialização de <see cref="vMedAtu"/>.</summary>
        [XmlElement("vMedAtu")]
        public string ProxyvMedAtu
        {
            get { return FormatacaoDecimal.Formatar(vMedAtu, 2, 4, "vMedAtu"); }
            set { vMedAtu = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>vConst - Fator de multiplicação do medidor (TDec_1302_1306; opcional)</summary>
        [XmlIgnore]
        public decimal? vConst { get; set; }

        /// <summary>Proxy de serialização de <see cref="vConst"/>.</summary>
        [XmlElement("vConst")]
        public string ProxyvConst
        {
            get { return FormatacaoDecimal.Formatar(vConst, 2, 6, "vConst"); }
            set { vConst = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vMed - Valor da medição (TDec_1302_1304)</summary>
        [XmlIgnore]
        public decimal vMed { get; set; }

        /// <summary>Proxy de serialização de <see cref="vMed"/>.</summary>
        [XmlElement("vMed")]
        public string ProxyvMed
        {
            get { return FormatacaoDecimal.Formatar(vMed, 2, 4, "vMed"); }
            set { vMed = FormatacaoDecimal.Ler(value); }
        }
    }
}
