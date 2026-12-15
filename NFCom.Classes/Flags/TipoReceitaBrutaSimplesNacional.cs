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
    /// <summary>Tipo de Receita Bruta do Simples Nacional referente ao cClassTrib do item (tag tpRBSN, tipo TRBSN do DFeTiposBasicos; NT 2026.005 v1.01).</summary>
    public enum TipoReceitaBrutaSimplesNacional
    {
        /// <summary>0 - Não é receita bruta</summary>
        [XmlEnum("0")]
        [Description("Não é receita bruta")]
        NaoEReceitaBruta = 0,

        /// <summary>1 - Receita bruta - interna</summary>
        [XmlEnum("1")]
        [Description("Receita bruta - interna")]
        ReceitaBrutaInterna = 1,

        /// <summary>2 - Receita bruta - interna sem cálculo de IBS e CBS</summary>
        [XmlEnum("2")]
        [Description("Receita bruta - interna sem cálculo de IBS e CBS")]
        ReceitaBrutaInternaSemCalculoIBSCBS = 2,

        /// <summary>3 - Receita bruta - exportação direta</summary>
        [XmlEnum("3")]
        [Description("Receita bruta - exportação direta")]
        ReceitaBrutaExportacaoDireta = 3,

        /// <summary>4 - Receita bruta - exportação indireta</summary>
        [XmlEnum("4")]
        [Description("Receita bruta - exportação indireta")]
        ReceitaBrutaExportacaoIndireta = 4,

        /// <summary>5 - Receita bruta - mercado interno e exportação</summary>
        [XmlEnum("5")]
        [Description("Receita bruta - mercado interno e exportação")]
        ReceitaBrutaMercadoInternoExportacao = 5,

        /// <summary>9 - Fornecimento incompatível com SN</summary>
        [XmlEnum("9")]
        [Description("Fornecimento incompatível com SN")]
        FornecimentoIncompativelSimplesNacional = 9
    }
}
