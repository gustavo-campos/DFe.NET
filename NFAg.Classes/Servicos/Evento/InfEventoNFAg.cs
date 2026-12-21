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
using System.Globalization;
using System.Xml.Serialization;
using DFe.Classes.Flags;
using NFAg.Classes.Flags;
using NFAg.Classes.Informacoes;

namespace NFAg.Classes.Servicos.Evento
{
    /// <summary>FP03 - infEvento - Grupo de informações do registro de eventos de <see cref="EventoNFAg"/>.</summary>
    [Serializable]
    public class InfEventoNFAg
    {
        /// <summary>
        /// FP04 - Id - Identificador da TAG a ser assinada: "ID" + tpEvento + chave da NFAg + nSeqEvento
        /// (nSeqEvento com zeros à esquerda para compor 3 dígitos). Pattern do XSD:
        /// <c>ID[0-9]{12}[A-Z0-9]{12}[0-9]{28}|ID[0-9]{12}[A-Z0-9]{12}[0-9]{29}</c>. Montado pelo consumidor.
        /// </summary>
        [XmlAttribute("Id")]
        public string Id { get; set; }

        /// <summary>
        /// FP05 - cOrgao - Código do órgão de recepção do Evento (TCOrgaoIBGE: tabela do IBGE estendida, 2 dígitos).
        /// <para>Pela regra K02 do MOC (Visão Geral §5), é a UF autorizadora, ou seja, o código IBGE da UF do
        /// emitente (cUF da chave). Mantido como texto porque o XSD aceita também 90, 91, 92 e 93.</para>
        /// </summary>
        [XmlElement("cOrgao")]
        public string cOrgao { get; set; }

        /// <summary>FP06 - tpAmb - Identificação do Ambiente: 1 - Produção / 2 - Homologação.</summary>
        [XmlElement("tpAmb")]
        public TipoAmbiente tpAmb { get; set; }

        /// <summary>FP07 - CNPJ - CNPJ do autor do Evento (TCnpj, 14).</summary>
        [XmlElement("CNPJ")]
        public string CNPJ { get; set; }

        /// <summary>FP08 - chNFAg - Chave de Acesso da NFAg vinculada ao Evento (TChDFe, 44).</summary>
        [XmlElement("chNFAg")]
        public string chNFAg { get; set; }

        /// <summary>FP09 - dhEvento - Data e Hora do Evento (TDateTimeUTC, AAAA-MM-DDTHH:MM:SS TZD).</summary>
        [XmlIgnore]
        public DateTimeOffset dhEvento { get; set; }

        /// <summary>Proxy de serialização de <see cref="dhEvento"/>.</summary>
        [XmlElement("dhEvento")]
        public string ProxydhEvento
        {
            get { return dhEvento.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture); }
            set { dhEvento = DateTimeOffset.Parse(value, CultureInfo.InvariantCulture); }
        }

        /// <summary>FP10 - tpEvento - Tipo do Evento (6 dígitos; ver <see cref="TipoEventoNFAg"/>).</summary>
        /// <remarks>Mantido como texto (6 dígitos) para que eventos novos do fisco, ainda sem valor em
        /// <see cref="TipoEventoNFAg"/>, sejam lidos sem erro. Use <see cref="TipoEvento"/> para o valor tipado.</remarks>
        [XmlElement("tpEvento")]
        public string tpEvento { get; set; }

        /// <summary>Valor tipado de <see cref="tpEvento"/>; <c>null</c> quando o código não está em <see cref="TipoEventoNFAg"/>.</summary>
        [XmlIgnore]
        public TipoEventoNFAg? TipoEvento
        {
            get { return TipoEventoNFAgConversao.DeCodigo(tpEvento); }
            set { tpEvento = value.HasValue ? ((int)value.Value).ToString(CultureInfo.InvariantCulture) : null; }
        }

        /// <summary>FP11 - nSeqEvento - Sequencial do evento para o mesmo tipo de evento (1-3 dígitos; para a maioria dos eventos será 1).</summary>
        [XmlElement("nSeqEvento")]
        public int nSeqEvento { get; set; }

        /// <summary>FP12 - detEvento - Informações do evento específico.</summary>
        [XmlElement("detEvento")]
        public DetEventoNFAg detEvento { get; set; }

        /// <summary>FP15 - infPAA - Grupo de informação do Provedor de Assinatura e Autorização (CNPJPAA). Pelas regras K17 e K18 do MOC Visão Geral 1.00l (§5), deve ser informado quando a NFAg é faturada por terceiro (tpFat = 2) e não deve ser informado nos demais casos, exceto em eventos do fisco; a documentação do XSD cita o faturamento conjunto (ver <see cref="InfPAANFAg"/>)</summary>
        [XmlElement("infPAA")]
        public InfPAANFAg infPAA { get; set; }
    }
}
