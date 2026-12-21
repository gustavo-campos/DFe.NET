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
    /// <summary>Indicador da origem da quantidade faturada (tag prod/indOrigemQtd, tipo TOrigemQtdAG; MOC Anexo I 1.00l, §3; valor 8 incluído pela NT 2026.004 v1.02, seção 7).</summary>
    public enum OrigemQuantidadeNFAg
    {
        /// <summary>1 - Média</summary>
        [XmlEnum("1")]
        [Description("Média")]
        Media = 1,

        /// <summary>2 - Medido</summary>
        [XmlEnum("2")]
        [Description("Medido")]
        Medido = 2,

        /// <summary>3 - Contratada</summary>
        [XmlEnum("3")]
        [Description("Contratada")]
        Contratada = 3,

        /// <summary>4 - Calculada ou estimada</summary>
        [XmlEnum("4")]
        [Description("Calculada ou estimada")]
        CalculadaEstimada = 4,

        /// <summary>5 - Residual calculado</summary>
        [XmlEnum("5")]
        [Description("Residual calculado")]
        ResidualCalculado = 5,

        /// <summary>6 - Sem quantidade</summary>
        [XmlEnum("6")]
        [Description("Sem quantidade")]
        SemQuantidade = 6,

        /// <summary>7 - Por faixa</summary>
        [XmlEnum("7")]
        [Description("Por faixa")]
        PorFaixa = 7,

        /// <summary>8 - Mínimo (NT 2026.004 v1.02, seção 7)</summary>
        [XmlEnum("8")]
        [Description("Mínimo")]
        Minimo = 8
    }
}
