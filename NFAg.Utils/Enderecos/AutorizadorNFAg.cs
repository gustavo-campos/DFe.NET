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

namespace NFAg.Utils.Enderecos
{
    /// <summary>
    /// Ambientes autorizadores da NFAg publicados no Portal da NFAg (página "Serviços").
    /// </summary>
    /// <remarks>
    /// A NFAg é autorizada apenas pela SEFAZ Virtual do RS para todas as UFs (MOC Visão Geral 1.00l, §3.8 "SEFAZ virtual" e
    /// cap. 12 "WS disponíveis"; portal https://dfe-portal.svrs.rs.gov.br/NFAG/Servicos, consultado em 21/12/2026). A enumeração
    /// existe para manter o mesmo formato das demais bibliotecas (NFCom, NF3e) caso surja um autorizador próprio.
    /// </remarks>
    public enum AutorizadorNFAg
    {
        /// <summary>SEFAZ Virtual Rio Grande do Sul, que atende todas as UFs.</summary>
        [Description("SEFAZ Virtual Rio Grande do Sul (SVRS)")]
        SVRS = 0
    }
}
