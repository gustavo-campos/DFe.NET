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
    /// <summary>Tipo de grandeza medida (tag tpGrMed, tipo TGrMed; MOC Anexo I #151).</summary>
    public enum GrandezaMedida
    {
        /// <summary>00 - Código 00 previsto no schema (TGrMed), sem descrição no MOC 1.00a</summary>
        [XmlEnum("00")]
        [Description("Código 00 previsto no schema (TGrMed), sem descrição no MOC 1.00a")]
        Codigo00 = 0,

        /// <summary>01 - Demanda</summary>
        [XmlEnum("01")]
        [Description("Demanda")]
        Demanda = 1,

        /// <summary>02 - Demanda Reativa</summary>
        [XmlEnum("02")]
        [Description("Demanda Reativa")]
        DemandaReativa = 2,

        /// <summary>03 - Energia Ativa</summary>
        [XmlEnum("03")]
        [Description("Energia Ativa")]
        EnergiaAtiva = 3,

        /// <summary>04 - Energia Ativa injetada</summary>
        [XmlEnum("04")]
        [Description("Energia Ativa injetada")]
        EnergiaAtivaInjetada = 4,

        /// <summary>05 - Energia Reativa</summary>
        [XmlEnum("05")]
        [Description("Energia Reativa")]
        EnergiaReativa = 5
    }
}
