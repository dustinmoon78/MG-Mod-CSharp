using System.Collections;
using System.Collections.Generic;

namespace _MGMod.types.models.Custom;

public class KeyMapType<T> : IEnumerable<KeyValuePair<string, T>>, IEnumerable
{
	public T MapBigmap { get; set; }

	public T MapShoreline { get; set; }

	public T MapRezervbase { get; set; }

	public T MapFactory4 { get; set; }

	public T MapWoods { get; set; }

	public T MapLighthouse { get; set; }

	public T MapInterchange { get; set; }

	public T MapLaboratory { get; set; }

	public T MapTarkovstreets { get; set; }

	public T MapSandbox { get; set; }

	public T MapLabyrinth { get; set; }

	public T MapUnknown { get; set; }

	public IEnumerator<KeyValuePair<string, T>> GetEnumerator()
	{
		yield return new KeyValuePair<string, T>("MapBigmap", MapBigmap);
		yield return new KeyValuePair<string, T>("MapShoreline", MapShoreline);
		yield return new KeyValuePair<string, T>("MapRezervbase", MapRezervbase);
		yield return new KeyValuePair<string, T>("MapFactory4", MapFactory4);
		yield return new KeyValuePair<string, T>("MapWoods", MapWoods);
		yield return new KeyValuePair<string, T>("MapLighthouse", MapLighthouse);
		yield return new KeyValuePair<string, T>("MapInterchange", MapInterchange);
		yield return new KeyValuePair<string, T>("MapLaboratory", MapLaboratory);
		yield return new KeyValuePair<string, T>("MapTarkovstreets", MapTarkovstreets);
		yield return new KeyValuePair<string, T>("MapSandbox", MapSandbox);
		yield return new KeyValuePair<string, T>("MapLabyrinth", MapLabyrinth);
		yield return new KeyValuePair<string, T>("MapUnknown", MapUnknown);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
