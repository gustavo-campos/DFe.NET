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
using System;
using System.IO;
using System.Xml;

namespace NFCom.Utils.Xml
{
    /// <summary>
    /// Monta os XMLs de distribuição da NFCom (<c>nfcomProc</c>) e do evento (<c>procEventoNFCom</c>) por composição
    /// dos XMLs originais.
    /// </summary>
    /// <remarks>
    /// A composição copia os nós assinados como foram enviados, sem reserializar, para que a assinatura digital
    /// continue válida byte a byte. Estrutura conforme <c>procNFCom_v1.00.xsd</c> e <c>procEventoNFCom_v1.00.xsd</c>.
    /// </remarks>
    public static class ComposicaoXmlNFCom
    {
        /// <summary>Namespace XML da NFCom.</summary>
        public const string Namespace = "http://www.portalfiscal.inf.br/nfcom";

        /// <summary>
        /// Monta o <c>nfcomProc</c> = NFCom assinada + protNFCom.
        /// </summary>
        /// <param name="xmlNFCom">XML da NFCom assinada (elemento <c>NFCom</c>).</param>
        /// <param name="xmlProtNFCom">XML do protocolo (elemento <c>protNFCom</c>), como devolvido pela SEFAZ.</param>
        /// <param name="versao">Versão do leiaute (atributo versao do nfcomProc).</param>
        /// <returns>O XML do nfcomProc.</returns>
        public static string MontarNfcomProc(string xmlNFCom, string xmlProtNFCom, string versao = "1.00")
        {
            return Montar("nfcomProc", versao, xmlNFCom, "NFCom", xmlProtNFCom, "protNFCom");
        }

        /// <summary>
        /// Monta o <c>procEventoNFCom</c> = eventoNFCom assinado + retEventoNFCom.
        /// </summary>
        /// <param name="xmlEvento">XML do evento assinado (elemento <c>eventoNFCom</c>).</param>
        /// <param name="xmlRetEvento">XML do retorno (elemento <c>retEventoNFCom</c>).</param>
        /// <param name="versao">Versão do leiaute.</param>
        /// <returns>O XML do procEventoNFCom.</returns>
        public static string MontarProcEvento(string xmlEvento, string xmlRetEvento, string versao = "1.00")
        {
            return Montar("procEventoNFCom", versao, xmlEvento, "eventoNFCom", xmlRetEvento, "retEventoNFCom");
        }

        /// <summary>
        /// Extrai, de um XML qualquer, o primeiro elemento da NFCom com o nome informado (ex.: <c>protNFCom</c> dentro de um
        /// <c>retNFCom</c>), preservando o conteúdo original.
        /// </summary>
        /// <param name="xml">XML de origem.</param>
        /// <param name="nomeElemento">Nome local do elemento no namespace da NFCom.</param>
        /// <returns>O XML do elemento, ou <c>null</c> quando não existe.</returns>
        public static string ExtrairElemento(string xml, string nomeElemento)
        {
            var documento = Carregar(xml);
            var nos = documento.GetElementsByTagName(nomeElemento, Namespace);
            return nos.Count > 0 ? nos[0].OuterXml : null;
        }

        private static string Montar(string raiz, string versao, string xmlPrimeiro, string nomePrimeiro, string xmlSegundo, string nomeSegundo)
        {
            if (string.IsNullOrWhiteSpace(xmlPrimeiro)) throw new ArgumentException("O XML de " + nomePrimeiro + " não foi informado.", nameof(xmlPrimeiro));
            if (string.IsNullOrWhiteSpace(xmlSegundo)) throw new ArgumentException("O XML de " + nomeSegundo + " não foi informado.", nameof(xmlSegundo));

            var primeiro = ObterElemento(xmlPrimeiro, nomePrimeiro);
            var segundo = ObterElemento(xmlSegundo, nomeSegundo);

            var documento = new XmlDocument { PreserveWhitespace = true };
            var elementoRaiz = documento.CreateElement(raiz, Namespace);
            elementoRaiz.SetAttribute("versao", versao);
            documento.AppendChild(elementoRaiz);
            elementoRaiz.AppendChild(documento.ImportNode(primeiro, true));
            elementoRaiz.AppendChild(documento.ImportNode(segundo, true));
            return documento.OuterXml;
        }

        private static XmlElement ObterElemento(string xml, string nome)
        {
            var documento = Carregar(xml);
            var raiz = documento.DocumentElement;
            if (raiz != null && raiz.LocalName == nome && raiz.NamespaceURI == Namespace) return raiz;

            var nos = documento.GetElementsByTagName(nome, Namespace);
            if (nos.Count == 0) throw new InvalidOperationException("O XML informado não contém o elemento " + nome + " da NFCom.");
            return (XmlElement)nos[0];
        }

        private static XmlDocument Carregar(string xml)
        {
            var configuracao = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
            var documento = new XmlDocument { PreserveWhitespace = true, XmlResolver = null };
            using (var leitor = XmlReader.Create(new StringReader(xml), configuracao))
            {
                documento.Load(leitor);
            }
            return documento;
        }
    }
}
