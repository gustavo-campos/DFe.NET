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
namespace NFCom.Servicos.Retornos
{
    /// <summary>
    /// Retorno de uma chamada a um webservice da NFCom, com os XMLs de envio e de retorno.
    /// </summary>
    /// <typeparam name="TRetorno">Classe do retorno desserializado (ex.: RetNFCom).</typeparam>
    public class RetornoServicoNFCom<TRetorno> where TRetorno : class
    {
        /// <summary>Cria o retorno.</summary>
        /// <param name="envioXml">XML enviado (sem o envelope SOAP e sem compactação).</param>
        /// <param name="retornoXml">XML devolvido pela SEFAZ (conteúdo de nfcomResultMsg).</param>
        /// <param name="retorno">Retorno desserializado.</param>
        public RetornoServicoNFCom(string envioXml, string retornoXml, TRetorno retorno)
        {
            EnvioXml = envioXml;
            RetornoXml = retornoXml;
            Retorno = retorno;
        }

        /// <summary>XML enviado (sem o envelope SOAP e sem compactação).</summary>
        public string EnvioXml { get; private set; }

        /// <summary>XML devolvido pela SEFAZ, exatamente como recebido.</summary>
        public string RetornoXml { get; private set; }

        /// <summary>Retorno desserializado.</summary>
        public TRetorno Retorno { get; private set; }
    }
}
