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
    /// <summary>
    /// tpEvento - Tipo do Evento da NF3e (MOC Visão Geral 1.00a §3.6 "Relação dos Tipos de Evento";
    /// 110300/110301 incluídos pela NT 2026.001 v1.01).
    /// <para>No XSD (eventoNF3eTiposBasico_v1.00.xsd) o tpEvento é uma string com pattern <c>[0-9]{6}</c>, sem enumeração.</para>
    /// </summary>
    public enum TipoEventoNF3e
    {
        /// <summary>110111 - Cancelamento (autor: empresa emitente; detalhe <c>evCancNF3e</c>).</summary>
        [XmlEnum("110111")]
        [Description("Cancelamento")]
        Cancelamento = 110111,

        /// <summary>110300 - Vinculação do Pagamento (autor: emissor do DFe; detalhe <c>evVincPgto</c>; NT 2026.001 v1.01).</summary>
        [XmlEnum("110300")]
        [Description("Vinculação do Pagamento")]
        VinculacaoPagamento = 110300,

        /// <summary>110301 - Cancelamento da Vinculação do Pagamento (autor: emissor do DFe; detalhe <c>evCancVincPgto</c>; NT 2026.001 v1.01).</summary>
        [XmlEnum("110301")]
        [Description("Cancelamento da Vinculação do Pagamento")]
        CancelamentoVinculacaoPagamento = 110301,

        /// <summary>240140 - Autorizado Substituição (autor: fisco emitente; evento de marcação, MOC Visão Geral §3.6).</summary>
        [XmlEnum("240140")]
        [Description("Autorizado Substituição")]
        AutorizadoSubstituicao = 240140,

        /// <summary>240150 - Autorizado Ajuste (autor: fisco emitente; evento de marcação).</summary>
        [XmlEnum("240150")]
        [Description("Autorizado Ajuste")]
        AutorizadoAjuste = 240150,

        /// <summary>240170 - Liberação Prazo Cancelamento (autor: fisco emitente).</summary>
        [XmlEnum("240170")]
        [Description("Liberação Prazo Cancelamento")]
        LiberacaoPrazoCancelamento = 240170
    }
}
