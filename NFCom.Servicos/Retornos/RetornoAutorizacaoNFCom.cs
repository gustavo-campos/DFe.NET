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
using NFCom.Classes.Servicos.Autorizacao;

namespace NFCom.Servicos.Retornos
{
    /// <summary>
    /// Retorno da recepção síncrona da NFCom (retNFCom), com o nfcomProc quando a NFCom foi autorizada.
    /// </summary>
    public class RetornoAutorizacaoNFCom : RetornoServicoNFCom<RetNFCom>
    {
        /// <summary>Cria o retorno.</summary>
        /// <param name="envioXml">XML da NFCom assinada enviada.</param>
        /// <param name="retornoXml">XML do retNFCom.</param>
        /// <param name="retorno">retNFCom desserializado.</param>
        /// <param name="procXml">XML do nfcomProc, quando houver protocolo de autorização.</param>
        public RetornoAutorizacaoNFCom(string envioXml, string retornoXml, RetNFCom retorno, string procXml)
            : base(envioXml, retornoXml, retorno)
        {
            ProcXml = procXml;
        }

        /// <summary>XML de distribuição (nfcomProc = NFCom + protNFCom), quando a NFCom foi autorizada (cStat 100 ou 150).</summary>
        public string ProcXml { get; private set; }

        /// <summary>
        /// Indica se o protocolo devolvido autoriza o uso da NFCom: cStat 100 (autorizado o uso) ou 150 (autorizado
        /// fora de prazo), conforme o MOC VG.
        /// </summary>
        public bool Autorizada
        {
            get
            {
                var prot = Retorno != null && Retorno.protNFCom != null ? Retorno.protNFCom.infProt : null;
                return prot != null && (prot.cStat == 100 || prot.cStat == 150);
            }
        }
    }
}
