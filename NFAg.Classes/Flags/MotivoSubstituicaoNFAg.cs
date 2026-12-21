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
    /// <summary>Motivo da substituição (tag gSub/motSub, tipo TMotSubAG; MOC Anexo I 1.00l, §3, #73).</summary>
    public enum MotivoSubstituicaoNFAg
    {
        /// <summary>01 - Erro de Leitura</summary>
        [XmlEnum("01")]
        [Description("Erro de Leitura")]
        ErroLeitura = 1,

        /// <summary>02 - Erro de Preço ou Erro de Tarifa</summary>
        [XmlEnum("02")]
        [Description("Erro de Preço ou Erro de Tarifa")]
        ErroPrecoTarifa = 2,

        /// <summary>03 - Decisão Judicial</summary>
        [XmlEnum("03")]
        [Description("Decisão Judicial")]
        DecisaoJudicial = 3,

        /// <summary>04 - Erro Cadastral</summary>
        [XmlEnum("04")]
        [Description("Erro Cadastral")]
        ErroCadastral = 4,

        /// <summary>05 - Erro de Tributação</summary>
        [XmlEnum("05")]
        [Description("Erro de Tributação")]
        ErroTributacao = 5,

        /// <summary>06 - Decisão da Reguladora</summary>
        [XmlEnum("06")]
        [Description("Decisão da Reguladora")]
        DecisaoReguladora = 6,

        /// <summary>07 - Acúmulo de Consumo</summary>
        [XmlEnum("07")]
        [Description("Acúmulo de Consumo")]
        AcumuloConsumo = 7,

        /// <summary>08 - Correção de Vazamento Interno</summary>
        [XmlEnum("08")]
        [Description("Correção de Vazamento Interno")]
        CorrecaoVazamentoInterno = 8,

        /// <summary>09 - Alteração de vencimento</summary>
        [XmlEnum("09")]
        [Description("Alteração de vencimento")]
        AlteracaoVencimento = 9
    }
}
