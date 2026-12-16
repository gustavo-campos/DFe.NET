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
using System.Threading.Tasks;
using NFCom.Classes.Servicos.Consulta;
using NFCom.Classes.Servicos.Evento;
using NFCom.Classes.Servicos.Status;
using NFCom.Servicos.Retornos;
using NFComDocumento = NFCom.Classes.NFCom;

namespace NFCom.Servicos
{
    /// <summary>
    /// Fachada dos serviços da NFCom (modelo 62, leiaute 1.00). Interface para permitir dublês nos testes.
    /// </summary>
    public interface IServicosNFCom : IDisposable
    {
        /// <summary>
        /// Prepara a NFCom para envio: gera a chave de acesso e o cDV, monta o QR Code, assina e valida contra o schema.
        /// </summary>
        /// <param name="nfcom">NFCom com os dados informados pelo emitente.</param>
        /// <returns>O XML da NFCom assinada.</returns>
        string Preparar(NFComDocumento nfcom);

        /// <summary>
        /// Prepara (ver <see cref="Preparar"/>) e envia a NFCom ao NFComRecepcao.
        /// </summary>
        /// <param name="nfcom">NFCom com os dados informados pelo emitente.</param>
        /// <returns>O retorno da SEFAZ.</returns>
        /// <exception cref="RetornoNaoProcessadoNFComException">A SEFAZ respondeu, mas o retorno não pôde ser processado; a exceção traz o XML enviado e a resposta bruta, que devem ser gravados (o documento pode já estar autorizado).</exception>
        RetornoAutorizacaoNFCom Autorizar(NFComDocumento nfcom);

        /// <summary>Versão assíncrona de <see cref="Autorizar"/>.</summary>
        /// <param name="nfcom">NFCom com os dados informados pelo emitente.</param>
        /// <returns>O retorno da SEFAZ.</returns>
        /// <exception cref="RetornoNaoProcessadoNFComException">A SEFAZ respondeu, mas o retorno não pôde ser processado; a exceção traz o XML enviado e a resposta bruta, que devem ser gravados (o documento pode já estar autorizado).</exception>
        Task<RetornoAutorizacaoNFCom> AutorizarAsync(NFComDocumento nfcom);

        /// <summary>
        /// Envia ao NFComRecepcao uma NFCom já assinada, sem alterar o XML.
        /// </summary>
        /// <param name="xmlNFComAssinada">XML da NFCom assinada.</param>
        /// <returns>O retorno da SEFAZ.</returns>
        /// <exception cref="RetornoNaoProcessadoNFComException">A SEFAZ respondeu, mas o retorno não pôde ser processado; a exceção traz o XML enviado e a resposta bruta, que devem ser gravados (o documento pode já estar autorizado).</exception>
        Task<RetornoAutorizacaoNFCom> EnviarXmlAssinadoAsync(string xmlNFComAssinada);

        /// <summary>Consulta a situação da NFCom (NFComConsulta).</summary>
        /// <param name="chave">Chave de acesso (44 posições).</param>
        /// <returns>O retorno da SEFAZ.</returns>
        Task<RetornoServicoNFCom<RetConsSitNFCom>> ConsultarSituacaoAsync(string chave);

        /// <summary>Consulta o status do serviço (NFComStatusServico) da UF e do ambiente configurados.</summary>
        /// <returns>O retorno da SEFAZ.</returns>
        Task<RetornoServicoNFCom<RetConsStatServNFCom>> ConsultarStatusServicoAsync();

        /// <summary>
        /// Gera o Id, assina, valida e envia um evento ao NFComRecepcaoEvento.
        /// </summary>
        /// <param name="evento">Evento com infEvento e detEvento preenchidos.</param>
        /// <returns>O retorno da SEFAZ.</returns>
        /// <exception cref="RetornoNaoProcessadoNFComException">A SEFAZ respondeu, mas o retorno não pôde ser processado; a exceção traz o XML enviado e a resposta bruta, que devem ser gravados (o evento pode já estar registrado).</exception>
        Task<RetornoEventoNFCom> EnviarEventoAsync(EventoNFCom evento);

        /// <summary>
        /// Monta e envia o evento de cancelamento (tpEvento 110111, MOC VG §3.6 e evCancNFCom_v1.00.xsd).
        /// </summary>
        /// <param name="chave">Chave de acesso da NFCom.</param>
        /// <param name="cnpjAutor">CNPJ do autor do evento (o emitente).</param>
        /// <param name="nProt">Protocolo de autorização da NFCom.</param>
        /// <param name="xJust">Justificativa (15 a 255 caracteres).</param>
        /// <param name="dhEvento">Data e hora do evento; padrão: agora, com o fuso local.</param>
        /// <param name="nSeqEvento">Sequencial do evento; o cancelamento usa 1.</param>
        /// <returns>O retorno da SEFAZ.</returns>
        /// <exception cref="RetornoNaoProcessadoNFComException">A SEFAZ respondeu, mas o retorno não pôde ser processado; a exceção traz o XML enviado e a resposta bruta, que devem ser gravados (o evento pode já estar registrado).</exception>
        Task<RetornoEventoNFCom> CancelarAsync(string chave, string cnpjAutor, string nProt, string xJust, DateTimeOffset? dhEvento = null, int nSeqEvento = 1);
    }
}
