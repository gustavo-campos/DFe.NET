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

namespace NFCom.Classes.Flags
{
    /// <summary>Código de Situação Tributária do PIS e da COFINS (tag CST dos grupos PIS e COFINS).</summary>
    public enum SituacaoTributariaPISCOFINSNFCom
    {
        /// <summary>01 - Tributável com alíquota básica</summary>
        [XmlEnum("01")]
        [Description("Tributável com alíquota básica")]
        Cst01 = 1,

        /// <summary>02 - Tributável com alíquota diferenciada</summary>
        [XmlEnum("02")]
        [Description("Tributável com alíquota diferenciada")]
        Cst02 = 2,

        /// <summary>06 - Tributável com alíquota zero</summary>
        [XmlEnum("06")]
        [Description("Tributável com alíquota zero")]
        Cst06 = 6,

        /// <summary>07 - Operação isenta de contribuição</summary>
        [XmlEnum("07")]
        [Description("Operação isenta de contribuição")]
        Cst07 = 7,

        /// <summary>08 - Operação sem incidência da contribuição</summary>
        [XmlEnum("08")]
        [Description("Operação sem incidência da contribuição")]
        Cst08 = 8,

        /// <summary>09 - Operação com suspensão da contribuição</summary>
        [XmlEnum("09")]
        [Description("Operação com suspensão da contribuição")]
        Cst09 = 9,

        /// <summary>49 - Outras operações de saída</summary>
        [XmlEnum("49")]
        [Description("Outras operações de saída")]
        Cst49 = 49
    }
}
