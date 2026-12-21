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

namespace NF3e.Classes.Informacoes
{
    /// <summary>#1 - infNF3e - Informações da NF3e (TNF3e/infNF3e).</summary>
    [Serializable]
    public class InfNF3e
    {
        /// <summary>#2 - versao - Versão do leiaute (TVerNF3e: 1.00)</summary>
        [XmlAttribute("versao")]
        public string versao { get; set; }

        /// <summary>#3 - Id - Identificador da tag a ser assinada: literal "NF3e" seguido da chave de acesso (44 dígitos)</summary>
        [XmlAttribute("Id")]
        public string Id { get; set; }

        /// <summary>#4 - ide - Identificação da NF3e (ver <see cref="IdeNF3e"/>)</summary>
        [XmlElement("ide")]
        public IdeNF3e ide { get; set; }

        /// <summary>#19 - emit - Identificação do emitente da NF3e (ver <see cref="EmitNF3e"/>)</summary>
        [XmlElement("emit")]
        public EmitNF3e emit { get; set; }

        /// <summary>#35 - dest - Identificação do destinatário / acessante (ver <see cref="DestNF3e"/>)</summary>
        [XmlElement("dest")]
        public DestNF3e dest { get; set; }

        /// <summary>#56 - acessante - Dados do acessante (ver <see cref="AcessanteNF3e"/>)</summary>
        [XmlElement("acessante")]
        public AcessanteNF3e acessante { get; set; }

        /// <summary>#69 - gSub - Grupo de informações da substituição (opcional) (ver <see cref="GSubNF3e"/>)</summary>
        [XmlElement("gSub")]
        public GSubNF3e gSub { get; set; }

        /// <summary>#79 - gJudic - Grupo de informações de decisão judicial (opcional) (ver <see cref="GJudicNF3e"/>)</summary>
        [XmlElement("gJudic")]
        public GJudicNF3e gJudic { get; set; }

        /// <summary>#81 - gGrContrat - Grupo de grandezas contratadas (0-20) (ver <see cref="GGrContrat"/>)</summary>
        [XmlElement("gGrContrat")]
        public List<GGrContrat> gGrContrat { get; set; }

        /// <summary>#86 - gMed - Grupo de medidores (0-20) (ver <see cref="GMed"/>)</summary>
        [XmlElement("gMed")]
        public List<GMed> gMed { get; set; }

        /// <summary>#91 - gSCEE - Grupo de informações do Sistema de Compensação de Energia Elétrica - SCEE (opcional) (ver <see cref="GSCEE"/>)</summary>
        [XmlElement("gSCEE")]
        public GSCEE gSCEE { get; set; }

        /// <summary>#105 - NFdet - Grupo de detalhamento de produtos e serviços (1-13) (ver <see cref="NFdet"/>)</summary>
        [XmlElement("NFdet")]
        public List<NFdet> NFdet { get; set; }

        /// <summary>#253 - total - Grupo de valores totais da NF3e (ver <see cref="TotalNF3e"/>)</summary>
        [XmlElement("total")]
        public TotalNF3e total { get; set; }

        /// <summary>pgtoVinc - Grupo de informações da vinculação da transação de pagamento (opcional; NT 2026.001 v1.01, seção 2) (ver <see cref="PgtoVincNF3e"/>)</summary>
        [XmlElement("pgtoVinc")]
        public PgtoVincNF3e pgtoVinc { get; set; }

        /// <summary>#273 - gFat - Grupo de informações da fatura (ver <see cref="GFatNF3e"/>)</summary>
        [XmlElement("gFat")]
        public GFatNF3e gFat { get; set; }

        /// <summary>#296 - gANEEL - Grupo de informações de interesse da ANEEL (TANEEL) (ver <see cref="GANEEL"/>)</summary>
        [XmlElement("gANEEL")]
        public GANEEL gANEEL { get; set; }

        /// <summary>#304 - autXML - Autorizados para download do XML (0-10) (ver <see cref="AutXMLNF3e"/>)</summary>
        [XmlElement("autXML")]
        public List<AutXMLNF3e> autXML { get; set; }

        /// <summary>#307 - infAdic - Informações adicionais (opcional) (ver <see cref="InfAdicNF3e"/>)</summary>
        [XmlElement("infAdic")]
        public InfAdicNF3e infAdic { get; set; }

        /// <summary>#310 - gRespTec - Informações do responsável técnico pela emissão do DF-e (opcional) (ver <see cref="RespTecNF3e"/>)</summary>
        [XmlElement("gRespTec")]
        public RespTecNF3e gRespTec { get; set; }
    }
}
