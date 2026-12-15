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
using NFCom.Utils.Validacao;

namespace NFCom.Testes.Comum;

/// <summary>
/// Acesso aos schemas XSD oficiais nos testes: o validador com os schemas embutidos em NFCom.Utils e a pasta
/// <c>Schemas</c> copiada para a saída do projeto de testes.
/// </summary>
internal static class SchemasTeste
{
    /// <summary>Validador com os schemas embutidos.</summary>
    public static readonly ValidadorSchemaNFCom Validador = new ValidadorSchemaNFCom();

    /// <summary>Pasta <c>Schemas</c> na saída do projeto de testes.</summary>
    public static string DiretorioSaida => Path.Combine(AppContext.BaseDirectory, "Schemas");

    /// <summary>Junta os erros de validação em um texto, para as mensagens dos asserts.</summary>
    /// <param name="xml">XML a validar.</param>
    /// <returns>Os erros separados por " | ", ou vazio quando válido.</returns>
    public static string ErrosDe(string xml)
    {
        return string.Join(" | ", Validador.Validar(xml));
    }
}
