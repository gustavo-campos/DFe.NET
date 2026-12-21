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
using NFAg.Classes.Servicos.Consulta;
using NFAg.Classes.Servicos.Evento;
using NFAg.Classes.Tributacao;
using NFAg.Classes.Servicos.Status;
using NFAg.Servicos.Retornos;
using NFAgDocumento = NFAg.Classes.NFAg;

namespace NFAg.Servicos
{
    /// <summary>
    /// Fachada dos serviços da NFAg (modelo 75, leiaute 1.00). Interface para permitir dublês nos testes.
    /// </summary>
    public interface IServicosNFAg : IDisposable
    {
        /// <summary>
        /// Prepara a NFAg para envio: gera a chave de acesso e o cDV, monta o QR Code, assina e valida contra o schema.
        /// </summary>
        /// <param name="nfag">NFAg com os dados informados pelo emitente.</param>
        /// <returns>O XML da NFAg assinada.</returns>
        string Preparar(NFAgDocumento nfag);

        /// <summary>
        /// Prepara (ver <see cref="Preparar"/>) e envia a NFAg ao NFAgRecepcao.
        /// </summary>
        /// <param name="nfag">NFAg com os dados informados pelo emitente.</param>
        /// <returns>O retorno da SEFAZ.</returns>
        /// <exception cref="RetornoNaoProcessadoNFAgException">A SEFAZ respondeu, mas o retorno não pôde ser processado; a exceção traz o XML enviado e a resposta bruta, que devem ser gravados (o documento pode já estar autorizado).</exception>
        RetornoAutorizacaoNFAg Autorizar(NFAgDocumento nfag);

        /// <summary>Versão assíncrona de <see cref="Autorizar"/>.</summary>
        /// <param name="nfag">NFAg com os dados informados pelo emitente.</param>
        /// <returns>O retorno da SEFAZ.</returns>
        /// <exception cref="RetornoNaoProcessadoNFAgException">A SEFAZ respondeu, mas o retorno não pôde ser processado; a exceção traz o XML enviado e a resposta bruta, que devem ser gravados (o documento pode já estar autorizado).</exception>
        Task<RetornoAutorizacaoNFAg> AutorizarAsync(NFAgDocumento nfag);

        /// <summary>
        /// Envia ao NFAgRecepcao uma NFAg já assinada, sem alterar o XML.
        /// </summary>
        /// <param name="xmlNFAgAssinada">XML da NFAg assinada.</param>
        /// <returns>O retorno da SEFAZ.</returns>
        /// <exception cref="RetornoNaoProcessadoNFAgException">A SEFAZ respondeu, mas o retorno não pôde ser processado; a exceção traz o XML enviado e a resposta bruta, que devem ser gravados (o documento pode já estar autorizado).</exception>
        Task<RetornoAutorizacaoNFAg> EnviarXmlAssinadoAsync(string xmlNFAgAssinada);

        /// <summary>Consulta a situação da NFAg (NFAgConsulta).</summary>
        /// <param name="chave">Chave de acesso (44 posições).</param>
        /// <returns>O retorno da SEFAZ.</returns>
        Task<RetornoServicoNFAg<RetConsSitNFAg>> ConsultarSituacaoAsync(string chave);

        /// <summary>Consulta o status do serviço (NFAgStatusServico) da UF e do ambiente configurados.</summary>
        /// <returns>O retorno da SEFAZ.</returns>
        Task<RetornoServicoNFAg<RetConsStatServNFAg>> ConsultarStatusServicoAsync();

        /// <summary>
        /// Gera o Id, assina, valida e envia um evento ao NFAgRecepcaoEvento.
        /// </summary>
        /// <param name="evento">Evento com infEvento e detEvento preenchidos.</param>
        /// <returns>O retorno da SEFAZ.</returns>
        /// <exception cref="RetornoNaoProcessadoNFAgException">A SEFAZ respondeu, mas o retorno não pôde ser processado; a exceção traz o XML enviado e a resposta bruta, que devem ser gravados (o evento pode já estar registrado).</exception>
        Task<RetornoEventoNFAg> EnviarEventoAsync(EventoNFAg evento);

        /// <summary>
        /// Monta e envia o evento de cancelamento (tpEvento 110111, MOC Visão Geral 1.00l, §6.1 "Evento de Cancelamento" e evCancNFAg_v1.00.xsd).
        /// </summary>
        /// <param name="chave">Chave de acesso da NFAg.</param>
        /// <param name="cnpjAutor">CNPJ do autor do evento (o emitente).</param>
        /// <param name="nProt">Protocolo de autorização da NFAg.</param>
        /// <param name="xJust">Justificativa (15 a 255 caracteres).</param>
        /// <param name="dhEvento">Data e hora do evento; padrão: agora, com o fuso local.</param>
        /// <param name="nSeqEvento">Sequencial do evento; o cancelamento usa 1 (regra L02 do MOC Visão Geral §6.1).</param>
        /// <param name="cnpjPAA">CNPJ do Provedor de Assinatura e Autorização (<c>infEvento/infPAA/CNPJPAA</c>). Informe quando a NFAg é
        /// faturada por terceiro (<c>tpFat = 2</c>): as regras K17/K18 do MOC Visão Geral 1.00l (§5) exigem o grupo nesse caso e
        /// o vedam nos demais. <c>null</c> ou vazio: o grupo não é enviado.</param>
        /// <returns>O retorno da SEFAZ.</returns>
        /// <exception cref="RetornoNaoProcessadoNFAgException">A SEFAZ respondeu, mas o retorno não pôde ser processado; a exceção traz o XML enviado e a resposta bruta, que devem ser gravados (o evento pode já estar registrado).</exception>
        Task<RetornoEventoNFAg> CancelarAsync(string chave, string cnpjAutor, string nProt, string xJust, DateTimeOffset? dhEvento = null, int nSeqEvento = 1, string cnpjPAA = null);

        /// <summary>
        /// Monta e envia o evento de vinculação do pagamento (tpEvento 110300, NT 2026.001 v1.01 seção 3 e evVincPgto_v1.00.xsd).
        /// </summary>
        /// <param name="chave">Chave de acesso da NFAg.</param>
        /// <param name="cnpjAutor">CNPJ do autor do evento (o emitente).</param>
        /// <param name="nProt">Protocolo de autorização da NFAg.</param>
        /// <param name="pagamento">Dados da transação de pagamento (TPagamentoRTC).</param>
        /// <param name="nSeqEvento">Sequencial do evento (1 a 99).</param>
        /// <param name="dhEvento">Data e hora do evento; padrão: agora, com o fuso local.</param>
        /// <param name="cnpjPAA">CNPJ do Provedor de Assinatura e Autorização (<c>infEvento/infPAA/CNPJPAA</c>). Informe quando a NFAg é
        /// faturada por terceiro (<c>tpFat = 2</c>): as regras K17/K18 do MOC Visão Geral 1.00l (§5) exigem o grupo nesse caso e
        /// o vedam nos demais. <c>null</c> ou vazio: o grupo não é enviado.</param>
        /// <returns>O retorno da SEFAZ.</returns>
        /// <exception cref="RetornoNaoProcessadoNFAgException">A SEFAZ respondeu, mas o retorno não pôde ser processado.</exception>
        Task<RetornoEventoNFAg> VincularPagamentoAsync(string chave, string cnpjAutor, string nProt, PagamentoRTC pagamento, int nSeqEvento = 1, DateTimeOffset? dhEvento = null, string cnpjPAA = null);

        /// <summary>
        /// Monta e envia o evento de cancelamento da vinculação do pagamento (tpEvento 110301, NT 2026.001 v1.01 seção 4 e evCancVincPgto_v1.00.xsd).
        /// </summary>
        /// <param name="chave">Chave de acesso da NFAg.</param>
        /// <param name="cnpjAutor">CNPJ do autor do evento (o emitente).</param>
        /// <param name="nProt">Protocolo de autorização da NFAg.</param>
        /// <param name="nProtVincPgto">Protocolo do evento de vinculação do pagamento a cancelar.</param>
        /// <param name="nSeqEvento">Sequencial do evento (1 a 99).</param>
        /// <param name="dhEvento">Data e hora do evento; padrão: agora, com o fuso local.</param>
        /// <param name="cnpjPAA">CNPJ do Provedor de Assinatura e Autorização (<c>infEvento/infPAA/CNPJPAA</c>). Informe quando a NFAg é
        /// faturada por terceiro (<c>tpFat = 2</c>): as regras K17/K18 do MOC Visão Geral 1.00l (§5) exigem o grupo nesse caso e
        /// o vedam nos demais. <c>null</c> ou vazio: o grupo não é enviado.</param>
        /// <returns>O retorno da SEFAZ.</returns>
        /// <exception cref="RetornoNaoProcessadoNFAgException">A SEFAZ respondeu, mas o retorno não pôde ser processado.</exception>
        Task<RetornoEventoNFAg> CancelarVinculacaoPagamentoAsync(string chave, string cnpjAutor, string nProt, string nProtVincPgto, int nSeqEvento = 1, DateTimeOffset? dhEvento = null, string cnpjPAA = null);
    }
}
