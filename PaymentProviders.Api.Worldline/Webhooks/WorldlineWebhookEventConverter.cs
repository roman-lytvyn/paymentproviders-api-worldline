using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Worldline.Models;

namespace PaymentProviders.Api.Worldline.Webhooks;

/// <summary>Reads the body of a webhook into a <see cref="WorldlineWebhookEvent"/>; the objects the event carries are read as the matching models.</summary>
internal sealed class WorldlineWebhookEventConverter : JsonConverter
{
	public override bool CanWrite => false;

	public override bool CanConvert(Type objectType) => objectType == typeof(WorldlineWebhookEvent);

	public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.Null)
			return null;

		reader.DateParseHandling = DateParseHandling.None;
		var json = JObject.Load(reader);
		return new WorldlineWebhookEvent
		{
			ApiVersion = Text(json["apiVersion"]),
			Created = Text(json["created"]),
			Id = Text(json["id"]),
			MerchantId = Text(json["merchantId"]),
			Type = Text(json["type"]),
			Payment = Read<PaymentResponse>(json["payment"], serializer),
			Refund = Read<RefundResponse>(json["refund"], serializer),
			Payout = Read<PayoutResponse>(json["payout"], serializer),
			Token = Read<TokenResponse>(json["token"], serializer),
			PaymentLink = Read<PaymentLinkResponse>(json["paymentLink"], serializer),
			DirectBatch = Read<GetBatchStatusResponse>(json["directBatch"], serializer)
		};
	}

	public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) =>
		throw new NotSupportedException();

	// Whatever object the body carries is kept, also for an event type this client does not know yet.
	private static T? Read<T>(JToken? token, JsonSerializer serializer) where T : class =>
		token == null || token.Type != JTokenType.Object ? null : token.ToObject<T>(serializer);

	private static string? Text(JToken? token) =>
		token == null || token.Type == JTokenType.Null ? null : token.Type == JTokenType.String ? (string?)token : token.ToString(Formatting.None);
}
