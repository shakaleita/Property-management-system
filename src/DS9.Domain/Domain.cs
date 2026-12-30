namespace DS9.Domain;

public sealed record Hold(Guid Id,string Property,string Applicant,DateTimeOffset Expires);
public sealed class PropertyRegister {
 private readonly object gate=new();
 private readonly HashSet<string> properties=new(StringComparer.OrdinalIgnoreCase);
 private readonly Dictionary<string,Hold> holds=new(StringComparer.OrdinalIgnoreCase);
 private readonly HashSet<string> sold=new(StringComparer.OrdinalIgnoreCase);
 public void Register(string property){ArgumentException.ThrowIfNullOrWhiteSpace(property);lock(gate)if(!properties.Add(property.Trim()))throw new InvalidOperationException("Duplicate property");}
 public Hold Reserve(string property,string applicant,DateTimeOffset now,DateTimeOffset expires){
  ArgumentException.ThrowIfNullOrWhiteSpace(property);ArgumentException.ThrowIfNullOrWhiteSpace(applicant);
  property=property.Trim();if(expires<=now)throw new ArgumentException("Expiry must follow current time");
  lock(gate){if(!properties.Contains(property)||sold.Contains(property)||(holds.TryGetValue(property,out var h)&&h.Expires>now))throw new InvalidOperationException("Property unavailable");
   var hold=new Hold(Guid.NewGuid(),property,applicant.Trim(),expires);holds[property]=hold;return hold;}
 }
 public void Confirm(string property,Guid hold,DateTimeOffset now){
  lock(gate){if(sold.Contains(property)||!holds.TryGetValue(property,out var h)||h.Id!=hold||h.Expires<=now)throw new InvalidOperationException("No matching active hold");sold.Add(property);holds.Remove(property);}
 }
 public bool IsSold(string property){lock(gate)return sold.Contains(property);}
}
