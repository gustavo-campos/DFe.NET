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
using NFCom.Classes.Servicos.Evento;

namespace NFCom.Servicos.Retornos
{
    /// <summary>
    /// Retorno da recepção de evento da NFCom (retEventoNFCom), com o procEventoNFCom quando o evento foi registrado.
    /// </summary>
    public class RetornoEventoNFCom : RetornoServicoNFCom<RetEventoNFCom>
    {
        /// <summary>Cria o retorno.</summary>
        /// <param name="envioXml">XML do evento assinado enviado.</param>
        /// <param name="retornoXml">XML do retEventoNFCom.</param>
        /// <param name="retorno">retEventoNFCom desserializado.</param>
        /// <param name="procXml">XML do procEventoNFCom, quando o evento foi registrado.</param>
        public RetornoEventoNFCom(string envioXml, string retornoXml, RetEventoNFCom retorno, string procXml)
            : base(envioXml, retornoXml, retorno)
        {
            ProcXml = procXml;
        }

        /// <summary>XML de distribuição do evento (procEventoNFCom), quando registrado (cStat 134, 135 ou 136).</summary>
        public string ProcXml { get; private set; }

        /// <summary>
        /// Indica se o evento foi registrado: cStat 135 (registrado e vinculado), 136 (registrado sem vínculo) ou
        /// 134 (registrado com alerta), conforme o MOC VG §4.5.
        /// </summary>
        public bool Registrado
        {
            get
            {
                var inf = Retorno != null ? Retorno.infEvento : null;
                return inf != null && (inf.cStat == 135 || inf.cStat == 136 || inf.cStat == 134);
            }
        }
    }
}
