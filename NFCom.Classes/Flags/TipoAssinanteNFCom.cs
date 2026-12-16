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
    /// <summary>Tipo de assinante (tag tpAssinante, tipo TAssinante).</summary>
    public enum TipoAssinanteNFCom
    {
        /// <summary>1 - Comercial</summary>
        [XmlEnum("1")]
        [Description("Comercial")]
        Comercial = 1,

        /// <summary>2 - Industrial</summary>
        [XmlEnum("2")]
        [Description("Industrial")]
        Industrial = 2,

        /// <summary>3 - Residencial/Pessoa Física</summary>
        [XmlEnum("3")]
        [Description("Residencial/Pessoa Física")]
        ResidencialPessoaFisica = 3,

        /// <summary>4 - Produtor Rural</summary>
        [XmlEnum("4")]
        [Description("Produtor Rural")]
        ProdutorRural = 4,

        /// <summary>5 - Órgão da administração pública estadual direta e suas fundações e autarquias, quando mantidas pelo poder público estadual e regidas por normas de direito público, nos termos do Convênio ICMS 107/95</summary>
        [XmlEnum("5")]
        [Description("Órgão da administração pública estadual direta e suas fundações e autarquias, quando mantidas pelo poder público estadual e regidas por normas de direito público, nos termos do Convênio ICMS 107/95")]
        OrgaoAdministracaoPublicaEstadual = 5,

        /// <summary>6 - Prestador de serviço de telecomunicação responsável pelo recolhimento do imposto incidente sobre a cessão dos meios de rede do prestador do serviço ao usuário final, nos termos do Convênio ICMS 17/13</summary>
        [XmlEnum("6")]
        [Description("Prestador de serviço de telecomunicação responsável pelo recolhimento do imposto incidente sobre a cessão dos meios de rede do prestador do serviço ao usuário final, nos termos do Convênio ICMS 17/13")]
        PrestadorServicoTelecomunicacao = 6,

        /// <summary>7 - Missões Diplomáticas, Repartições Consulares e Organismos Internacionais, nos termos do Convênio ICMS 158/94</summary>
        [XmlEnum("7")]
        [Description("Missões Diplomáticas, Repartições Consulares e Organismos Internacionais, nos termos do Convênio ICMS 158/94")]
        MissoesDiplomaticas = 7,

        /// <summary>8 - Igrejas e Templos de qualquer natureza</summary>
        [XmlEnum("8")]
        [Description("Igrejas e Templos de qualquer natureza")]
        IgrejasTemplos = 8,

        /// <summary>99 - Outros não especificados anteriormente</summary>
        [XmlEnum("99")]
        [Description("Outros não especificados anteriormente")]
        Outros = 99
    }
}
