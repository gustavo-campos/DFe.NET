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
using System.Security.Cryptography.X509Certificates;
using DFe.Utils;
using DFe.Utils.Assinatura;
using NFCom.Classes.Servicos.Evento;

namespace NFCom.Utils.Extensoes
{
    /// <summary>
    /// Extensões do evento da NFCom (<c>eventoNFCom</c>): Id, assinatura e serialização.
    /// </summary>
    public static class ExtEventoNFCom
    {
        /// <summary>
        /// Monta o Id do evento: "ID" + tpEvento (6) + chave da NFCom (44) + nSeqEvento com 3 dígitos
        /// (MOC VG, campo FP04; regra K04).
        /// </summary>
        /// <param name="evento">Evento com infEvento preenchido.</param>
        /// <returns>O Id gerado, também gravado em <c>infEvento/@Id</c>.</returns>
        public static string GerarId(this EventoNFCom evento)
        {
            if (evento == null || evento.infEvento == null) throw new ArgumentNullException(nameof(evento));
            var inf = evento.infEvento;
            if (string.IsNullOrEmpty(inf.tpEvento) || inf.tpEvento.Length != 6) throw new InvalidOperationException("O tpEvento deve ter 6 dígitos.");
            if (string.IsNullOrEmpty(inf.chNFCom) || inf.chNFCom.Length != 44) throw new InvalidOperationException("A chave da NFCom do evento deve ter 44 caracteres.");
            if (inf.nSeqEvento < 1 || inf.nSeqEvento > 999) throw new InvalidOperationException("O nSeqEvento deve estar entre 1 e 999.");

            inf.Id = "ID" + inf.tpEvento + inf.chNFCom + inf.nSeqEvento.ToString("D3", CultureInfo.InvariantCulture);
            return inf.Id;
        }

        /// <summary>
        /// Assina o grupo infEvento e preenche <c>Signature</c>.
        /// </summary>
        /// <param name="evento">Evento com o Id gerado.</param>
        /// <param name="certificado">Certificado digital do autor do evento, com chave privada.</param>
        public static void Assinar(this EventoNFCom evento, X509Certificate2 certificado)
        {
            if (evento == null || evento.infEvento == null) throw new ArgumentNullException(nameof(evento));
            if (certificado == null) throw new ArgumentNullException(nameof(certificado));
            if (string.IsNullOrEmpty(evento.infEvento.Id)) throw new InvalidOperationException("Gere o Id do evento antes de assinar.");

            evento.Signature = null;
            evento.Signature = AssinaturaDigital.Assina(evento, evento.infEvento.Id, certificado);
        }

        /// <summary>
        /// Serializa o evento em XML.
        /// </summary>
        /// <param name="evento">Evento.</param>
        /// <returns>O XML do evento.</returns>
        public static string ObterXmlString(this EventoNFCom evento)
        {
            if (evento == null) throw new ArgumentNullException(nameof(evento));
            return FuncoesXml.ClasseParaXmlString(evento);
        }
    }
}
