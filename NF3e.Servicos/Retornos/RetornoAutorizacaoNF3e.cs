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
using NF3e.Classes.Servicos.Autorizacao;

namespace NF3e.Servicos.Retornos
{
    /// <summary>
    /// Retorno da recepção síncrona da NF3e (retNF3e), com o nf3eProc quando a NF3e foi autorizada.
    /// </summary>
    public class RetornoAutorizacaoNF3e : RetornoServicoNF3e<RetNF3e>
    {
        /// <summary>Cria o retorno.</summary>
        /// <param name="envioXml">XML da NF3e assinada enviada.</param>
        /// <param name="retornoXml">XML do retNF3e.</param>
        /// <param name="retorno">retNF3e desserializado.</param>
        /// <param name="procXml">XML do nf3eProc, quando houver protocolo de autorização.</param>
        public RetornoAutorizacaoNF3e(string envioXml, string retornoXml, RetNF3e retorno, string procXml)
            : base(envioXml, retornoXml, retorno)
        {
            ProcXml = procXml;
        }

        /// <summary>XML de distribuição (nf3eProc = NF3e + protNF3e), quando a NF3e foi autorizada (cStat 100 ou 150).</summary>
        public string ProcXml { get; private set; }

        /// <summary>
        /// Indica se o protocolo devolvido autoriza o uso da NF3e: cStat 100 (autorizado o uso) ou 150 (autorizado
        /// fora de prazo), conforme o MOC VG.
        /// </summary>
        public bool Autorizada
        {
            get
            {
                var prot = Retorno != null && Retorno.protNF3e != null ? Retorno.protNF3e.infProt : null;
                return prot != null && (prot.cStat == 100 || prot.cStat == 150);
            }
        }
    }
}
