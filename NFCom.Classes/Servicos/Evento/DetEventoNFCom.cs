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
using System.Xml;
using System.Xml.Serialization;

namespace NFCom.Classes.Servicos.Evento
{
    /// <summary>
    /// FP12 - detEvento - Informações do evento específico. No XSD o conteúdo é um único <c>xs:any processContents="skip"</c>
    /// (FP14), validado pela SEFAZ contra o schema do evento conforme tpEvento + versaoEvento (regra K06).
    /// </summary>
    [Serializable]
    public class DetEventoNFCom
    {
        /// <summary>FP13 - versaoEvento - Versão do leiaute específico do evento (pattern <c>1\.(0[0-9]|[1-9][0-9])</c>; atualmente "1.00").</summary>
        [XmlAttribute("versaoEvento")]
        public string versaoEvento { get; set; } = "1.00";

        /// <summary>
        /// FP14 - any - XML do evento específico. Informe exatamente um dos tipos:
        /// <see cref="EvCancNFCom"/> (110111), <see cref="EvVincPgto"/> (110300), <see cref="EvCancVincPgto"/> (110301),
        /// <see cref="EvTribSN"/> (412140) ou <see cref="EvCancTribSN"/> (412141).
        /// </summary>
        [XmlElement("evCancNFCom", typeof(EvCancNFCom))]
        [XmlElement("evVincPgto", typeof(EvVincPgto))]
        [XmlElement("evCancVincPgto", typeof(EvCancVincPgto))]
        [XmlElement("evTribSN", typeof(EvTribSN))]
        [XmlElement("evCancTribSN", typeof(EvCancTribSN))]
        public DetalheEventoNFCom Evento { get; set; }

        /// <summary>
        /// FP14 - any - XML de evento sem classe correspondente (ex.: eventos de marcação do fisco 2401xx/240170,
        /// cujos schemas específicos não constam do pacote PL_NFCOM_1.00). Preenchido na desserialização para não perder o conteúdo;
        /// não informe junto com <see cref="Evento"/>.
        /// </summary>
        [XmlAnyElement]
        public XmlElement EventoNaoMapeado { get; set; }
    }
}
