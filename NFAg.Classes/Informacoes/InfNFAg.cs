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
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NFAg.Classes.Informacoes
{
    /// <summary>#1 - infNFAg - Informações da NFAg (TNFAg/infNFAg; MOC Anexo I 1.00l, §3).</summary>
    [Serializable]
    public class InfNFAg
    {
        /// <summary>#2 - versao - Versão do leiaute (TVerNFAg: 1.00)</summary>
        [XmlAttribute("versao")]
        public string versao { get; set; }

        /// <summary>#3 - Id - Identificador da tag a ser assinada: literal "NFAG" (em maiúsculas, conforme o pattern NFAG[0-9]{6}[A-Z0-9]{12}[0-9]{26} do XSD) seguido da chave de acesso (44 posições)</summary>
        [XmlAttribute("Id")]
        public string Id { get; set; }

        /// <summary>#4 - ide - Identificação da NFAg (ver <see cref="IdeNFAg"/>)</summary>
        [XmlElement("ide")]
        public IdeNFAg ide { get; set; }

        /// <summary>#26 - emit - Identificação do emitente da NFAg (ver <see cref="EmitNFAg"/>)</summary>
        [XmlElement("emit")]
        public EmitNFAg emit { get; set; }

        /// <summary>dest - Identificação do destinatário (ver <see cref="DestNFAg"/>)</summary>
        [XmlElement("dest")]
        public DestNFAg dest { get; set; }

        /// <summary>#63 - ligacao - Dados da ligação (opcional no XSD; o Anexo I indica 1-1, dispensado para tpFat = 5) (ver <see cref="LigacaoNFAg"/>)</summary>
        [XmlElement("ligacao")]
        public LigacaoNFAg ligacao { get; set; }

        /// <summary>#71 - gSub - Grupo de informações da substituição (opcional) (ver <see cref="GSubNFAg"/>)</summary>
        [XmlElement("gSub")]
        public GSubNFAg gSub { get; set; }

        /// <summary>#74 - gMed - Grupo de informações dos medidores (0-99) (ver <see cref="GMedNFAg"/>)</summary>
        [XmlElement("gMed")]
        public List<GMedNFAg> gMed { get; set; }

        /// <summary>#79 - gFatConjunto - Grupo de informações do faturamento conjunto (opcional; obrigatório para tpFat = 3) (ver <see cref="GFatConjuntoNFAg"/>)</summary>
        [XmlElement("gFatConjunto")]
        public GFatConjuntoNFAg gFatConjunto { get; set; }

        /// <summary>det - Detalhamento de produtos e serviços (1-990) (ver <see cref="DetNFAg"/>)</summary>
        [XmlElement("det")]
        public List<DetNFAg> det { get; set; }

        /// <summary>#217 - total - Dados dos totais da NFAg (ver <see cref="TotalNFAg"/>)</summary>
        [XmlElement("total")]
        public TotalNFAg total { get; set; }

        /// <summary>pgtoVinc - Grupo de informações da vinculação com a transação de pagamento (opcional; NT 2026.001 v1.01, seção 2) (ver <see cref="PgtoVincNFAg"/>)</summary>
        [XmlElement("pgtoVinc")]
        public PgtoVincNFAg pgtoVinc { get; set; }

        /// <summary>gFat - Grupo de informações de controle da fatura (opcional no XSD; obrigatório para tpFat 1, 3 e 5 e vedado para tpFat 2 e 4, NT 2026.004 v1.02 seção 8) (ver <see cref="GFatNFAg"/>)</summary>
        [XmlElement("gFat")]
        public GFatNFAg gFat { get; set; }

        /// <summary>#273 - gAgencia - Grupo de informações da agência reguladora (opcional no XSD; vedado para tpFat = 5, NT 2026.004 v1.02 seção 8) (ver <see cref="GAgenciaNFAg"/>)</summary>
        [XmlElement("gAgencia")]
        public GAgenciaNFAg gAgencia { get; set; }

        /// <summary>#291 - gQualiAgua - Informações sobre a qualidade da água (opcional) (ver <see cref="GQualiAguaNFAg"/>)</summary>
        [XmlElement("gQualiAgua")]
        public GQualiAguaNFAg gQualiAgua { get; set; }

        /// <summary>#304 - autXML - Autorizados para download do XML do DF-e (0-10) (ver <see cref="AutXMLNFAg"/>)</summary>
        [XmlElement("autXML")]
        public List<AutXMLNFAg> autXML { get; set; }

        /// <summary>#307 - infAdic - Informações adicionais (opcional) (ver <see cref="InfAdicNFAg"/>)</summary>
        [XmlElement("infAdic")]
        public InfAdicNFAg infAdic { get; set; }

        /// <summary>infPAA - Grupo de informação do Provedor de Assinatura e Autorização (opcional; MOC Visão Geral 1.00l, §4.1, Grupo E-1) (ver <see cref="InfPAANFAg"/>)</summary>
        [XmlElement("infPAA")]
        public InfPAANFAg infPAA { get; set; }

        /// <summary>gRespTec - Informações do responsável técnico pela emissão do DF-e (TRespTec; opcional) (ver <see cref="RespTecNFAg"/>)</summary>
        [XmlElement("gRespTec")]
        public RespTecNFAg gRespTec { get; set; }
    }
}
