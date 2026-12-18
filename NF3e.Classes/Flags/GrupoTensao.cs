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
using System.ComponentModel;
using System.Xml.Serialization;

namespace NF3e.Classes.Flags
{
    /// <summary>Grupo e Subgrupo de Tensão (tag tpGrpTensao, tipo TGrpTensao; MOC Anexo I #64).</summary>
    public enum GrupoTensao
    {
        /// <summary>01 - A1 - Alta Tensão (230kV ou mais)</summary>
        [XmlEnum("01")]
        [Description("A1 - Alta Tensão (230kV ou mais)")]
        A1 = 1,

        /// <summary>02 - A2 - Alta Tensão (88 a 138kV)</summary>
        [XmlEnum("02")]
        [Description("A2 - Alta Tensão (88 a 138kV)")]
        A2 = 2,

        /// <summary>03 - A3 - Alta Tensão (69kV)</summary>
        [XmlEnum("03")]
        [Description("A3 - Alta Tensão (69kV)")]
        A3 = 3,

        /// <summary>04 - A3a - Alta Tensão (30kV a 44kV)</summary>
        [XmlEnum("04")]
        [Description("A3a - Alta Tensão (30kV a 44kV)")]
        A3a = 4,

        /// <summary>05 - A4 - Alta Tensão (2,3kV a 25kV)</summary>
        [XmlEnum("05")]
        [Description("A4 - Alta Tensão (2,3kV a 25kV)")]
        A4 = 5,

        /// <summary>06 - AS - Alta Tensão Subterrâneo</summary>
        [XmlEnum("06")]
        [Description("AS - Alta Tensão Subterrâneo")]
        AS = 6,

        /// <summary>07 - B1 - Residencial</summary>
        [XmlEnum("07")]
        [Description("B1 - Residencial")]
        B1Residencial = 7,

        /// <summary>08 - B1 - Residencial Baixa Renda</summary>
        [XmlEnum("08")]
        [Description("B1 - Residencial Baixa Renda")]
        B1ResidencialBaixaRenda = 8,

        /// <summary>09 - B2 - Rural</summary>
        [XmlEnum("09")]
        [Description("B2 - Rural")]
        B2Rural = 9,

        /// <summary>10 - B2 - Cooperativa de Eletrificação Rural</summary>
        [XmlEnum("10")]
        [Description("B2 - Cooperativa de Eletrificação Rural")]
        B2CooperativaEletrificacaoRural = 10,

        /// <summary>11 - B2 - Serviço Público de Irrigação</summary>
        [XmlEnum("11")]
        [Description("B2 - Serviço Público de Irrigação")]
        B2ServicoPublicoIrrigacao = 11,

        /// <summary>12 - B3 - Demais Classes</summary>
        [XmlEnum("12")]
        [Description("B3 - Demais Classes")]
        B3DemaisClasses = 12,

        /// <summary>13 - B4a - Iluminação Pública - rede de distribuição</summary>
        [XmlEnum("13")]
        [Description("B4a - Iluminação Pública - rede de distribuição")]
        B4aIluminacaoPublicaRede = 13,

        /// <summary>14 - B4b - Iluminação Pública - bulbo de lâmpada</summary>
        [XmlEnum("14")]
        [Description("B4b - Iluminação Pública - bulbo de lâmpada")]
        B4bIluminacaoPublicaBulbo = 14
    }
}
