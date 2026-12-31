// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Stationeers.ModKit;
using Xunit;

namespace ExampleMod.Tests;

public sealed class ExampleSmokeTests {
	[Fact]
	public void StationeersHash_IsDeterministic() {
		int a = StationeersHash.Compute("ExampleMod");
		int b = StationeersHash.Compute("ExampleMod");
		Assert.Equal(a, b);
		Assert.NotEqual(0, a);
	}
}
