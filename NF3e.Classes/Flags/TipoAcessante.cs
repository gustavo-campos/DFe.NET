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
    /// <summary>Tipo de Acessante (tag tpAcesso, tipo TAcessante; MOC Anexo I #59).</summary>
    public enum TipoAcessante
    {
        /// <summary>0 - Gerador</summary>
        [XmlEnum("0")]
        [Description("Gerador")]
        Gerador = 0,

        /// <summary>1 - Cativo</summary>
        [XmlEnum("1")]
        [Description("Cativo")]
        Cativo = 1,

        /// <summary>2 - Livre</summary>
        [XmlEnum("2")]
        [Description("Livre")]
        Livre = 2,

        /// <summary>3 - Parcialmente Livre</summary>
        [XmlEnum("3")]
        [Description("Parcialmente Livre")]
        ParcialmenteLivre = 3,

        /// <summary>4 - Consumidor Especial</summary>
        [XmlEnum("4")]
        [Description("Consumidor Especial")]
        ConsumidorEspecial = 4,

        /// <summary>5 - Parcialmente Especial</summary>
        [XmlEnum("5")]
        [Description("Parcialmente Especial")]
        ParcialmenteEspecial = 5,

        /// <summary>6 - Comunhão</summary>
        [XmlEnum("6")]
        [Description("Comunhão")]
        Comunhao = 6,

        /// <summary>7 - Suprimento</summary>
        [XmlEnum("7")]
        [Description("Suprimento")]
        Suprimento = 7,

        /// <summary>8 - Distribuidora</summary>
        [XmlEnum("8")]
        [Description("Distribuidora")]
        Distribuidora = 8
    }
}
