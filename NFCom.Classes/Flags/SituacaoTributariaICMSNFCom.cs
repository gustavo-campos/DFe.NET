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
    /// <summary>Código de Situação Tributária do ICMS dos grupos ICMS00, ICMS20, ICMS40, ICMS51, ICMS90 e ICMSSN (tag CST). Cada grupo aceita apenas o(s) código(s) previsto(s) no XSD.</summary>
    public enum SituacaoTributariaICMSNFCom
    {
        /// <summary>00 - Tributação normal ICMS</summary>
        [XmlEnum("00")]
        [Description("Tributação normal ICMS")]
        Cst00 = 0,

        /// <summary>20 - Tributação com BC reduzida do ICMS</summary>
        [XmlEnum("20")]
        [Description("Tributação com BC reduzida do ICMS")]
        Cst20 = 20,

        /// <summary>40 - Isenta</summary>
        [XmlEnum("40")]
        [Description("Isenta")]
        Cst40 = 40,

        /// <summary>41 - Não tributada</summary>
        [XmlEnum("41")]
        [Description("Não tributada")]
        Cst41 = 41,

        /// <summary>51 - Diferimento</summary>
        [XmlEnum("51")]
        [Description("Diferimento")]
        Cst51 = 51,

        /// <summary>90 - ICMS outros / Outros SN</summary>
        [XmlEnum("90")]
        [Description("ICMS outros / Outros SN")]
        Cst90 = 90
    }
}
