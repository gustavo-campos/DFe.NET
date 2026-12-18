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
    /// <summary>Bandeira tarifária (tag tpBand, tipo TBand; MOC Anexo I #141; o tipo 5 (Escassez Hídrica) consta do schema vigente).</summary>
    public enum TipoBandeira
    {
        /// <summary>1 - Verde</summary>
        [XmlEnum("1")]
        [Description("Verde")]
        Verde = 1,

        /// <summary>2 - Amarela</summary>
        [XmlEnum("2")]
        [Description("Amarela")]
        Amarela = 2,

        /// <summary>3 - Vermelha patamar 1</summary>
        [XmlEnum("3")]
        [Description("Vermelha patamar 1")]
        VermelhaPatamar1 = 3,

        /// <summary>4 - Vermelha patamar 2</summary>
        [XmlEnum("4")]
        [Description("Vermelha patamar 2")]
        VermelhaPatamar2 = 4,

        /// <summary>5 - Escassez Hídrica</summary>
        [XmlEnum("5")]
        [Description("Escassez Hídrica")]
        EscassezHidrica = 5
    }
}
