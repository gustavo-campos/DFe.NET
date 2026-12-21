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

namespace NFAg.Classes.Flags
{
    /// <summary>Categoria da ligação (tag prod/tpCategoria, tipo TCategAG; MOC Anexo I 1.00l, §3, #109).</summary>
    public enum CategoriaLigacaoNFAg
    {
        /// <summary>01 - Comercial</summary>
        [XmlEnum("01")]
        [Description("Comercial")]
        Comercial = 1,

        /// <summary>02 - Consumo Próprio</summary>
        [XmlEnum("02")]
        [Description("Consumo Próprio")]
        ConsumoProprio = 2,

        /// <summary>04 - Industrial</summary>
        [XmlEnum("04")]
        [Description("Industrial")]
        Industrial = 4,

        /// <summary>06 - Residencial</summary>
        [XmlEnum("06")]
        [Description("Residencial")]
        Residencial = 6,

        /// <summary>07 - Rural</summary>
        [XmlEnum("07")]
        [Description("Rural")]
        Rural = 7,

        /// <summary>08 - Serviço Público</summary>
        [XmlEnum("08")]
        [Description("Serviço Público")]
        ServicoPublico = 8,

        /// <summary>09 - Social</summary>
        [XmlEnum("09")]
        [Description("Social")]
        Social = 9,

        /// <summary>10 - Mista</summary>
        [XmlEnum("10")]
        [Description("Mista")]
        Mista = 10,

        /// <summary>11 - Residencial/Comercial</summary>
        [XmlEnum("11")]
        [Description("Residencial/Comercial")]
        ResidencialComercial = 11,

        /// <summary>12 - Residencial/Industrial</summary>
        [XmlEnum("12")]
        [Description("Residencial/Industrial")]
        ResidencialIndustrial = 12,

        /// <summary>99 - Outras</summary>
        [XmlEnum("99")]
        [Description("Outras")]
        Outras = 99
    }
}
