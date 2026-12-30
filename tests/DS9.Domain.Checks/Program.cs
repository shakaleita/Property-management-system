using DS9.Domain;
int passed=0;
void Check(bool ok){if(!ok)throw new Exception("Assertion failed");passed++;}
void Reject(Action a){try{a();}catch(ArgumentException){passed++;return;}catch(InvalidOperationException){passed++;return;}throw new Exception("Expected rejection");}
var p=new PropertyRegister();p.Register("P01");var t=DateTimeOffset.UnixEpoch;var a=p.Reserve("P01","A",t,t.AddHours(1));Reject(()=>p.Reserve("p01","B",t,t.AddHours(2)));Reject(()=>p.Confirm("P01",a.Id,t.AddHours(1)));var b=p.Reserve("P01","B",t.AddHours(1),t.AddHours(2));Reject(()=>p.Confirm("P01",a.Id,t.AddHours(1)));p.Confirm("P01",b.Id,t.AddHours(1));Check(p.IsSold("p01"));Reject(()=>p.Reserve("P01","C",t.AddHours(2),t.AddHours(3)));
Console.WriteLine($"PASS: {passed} domain assertions");
