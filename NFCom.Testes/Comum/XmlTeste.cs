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

using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NFCom.Testes.Comum;

/// <summary>
/// Comparação de XMLs nos testes de ida e volta, ignorando a ordem dos atributos e as declarações de namespace redundantes (o
/// <see cref="System.Xml.Serialization.XmlSerializer"/> escreve <c>versao</c> antes de <c>xmlns</c>; a SEFAZ, depois).
/// </summary>
internal static class XmlTeste
{
    /// <summary>Verifica se dois XMLs têm os mesmos elementos, textos e atributos, em qualquer ordem de atributos.</summary>
    /// <param name="esperado">XML esperado.</param>
    /// <param name="atual">XML obtido.</param>
    public static void AssertEquivalente(string esperado, string atual)
    {
        Assert.AreEqual(Normalizar(esperado), Normalizar(atual));
    }

    private static string Normalizar(string xml)
    {
        var elemento = XElement.Parse(xml, LoadOptions.PreserveWhitespace);
        foreach (var e in elemento.DescendantsAndSelf())
        {
            var atributos = e.Attributes().Where(a => !a.IsNamespaceDeclaration).OrderBy(a => a.Name.ToString(), System.StringComparer.Ordinal).ToList();
            e.RemoveAttributes();
            e.Add(atributos);
        }
        return elemento.ToString(SaveOptions.DisableFormatting);
    }
}
