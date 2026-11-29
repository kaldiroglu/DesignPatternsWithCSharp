# Tests — Decorator

*Claude Opus 5 (claude-opus-5) — Created on 2026-08-19*

For further enquiry please contact Akin Kaldiroglu at akin@kaldiroglu.dev

82 xUnit tests in one project, `tests/Decorator.Tests`. All of them are **unit tests**: no
network and no wall clock. One touches the filesystem — `InvoiceStreamTests` goes through
`InvoiceStreamDemo`, which writes to two `Path.GetTempFileName()` paths and deletes both in
a `finally`. The remote price feed is simulated in memory and time is a `ManualClock`, so
nothing is timing-dependent and every run produces the same numbers.

## What the tests are for

They are the instrument the teaching claims are read off. A decorator chain's behavior is
mostly invisible — the point of the pattern is that the component cannot tell it has been
wrapped — so the only honest way to teach it is to measure what actually happened:

- **How many times the supplier was called.** Caching forwards zero times on a hit;
  retrying forwards several; logging forwards once and writes two lines, or four, depending
  on whether it sits inside or outside the retry.
- **What the bytes came to.** Encrypted bytes do not compress, so one ordering produces a
  larger file than the other, and the test asserts both sizes rather than describing the
  effect.
- **What the picture looks like.** The visual tests compare rendered character grids
  against the strings the Java port produces, character for character.

Where a number appears in `README.md` or on a slide, a test asserts it. Counts are taken
from the code, not restated: the five toppings behind `2⁵ − 1 = 31` are the concrete
`Topping` classes, the five concerns behind 32 configurations and 325 classes are the
boolean parameters of `FlaggedPriceFeed`, and the class counts the GoF runs print ("Six
classes", "Four classes", "three times", "eleven more") are counted from their namespaces.

## Layout

| File | Tests | What it holds |
|---|---|---|
| `Toast/ToastTests.cs` | 7 | The Ayvalık toast shop: welded prices against five topping classes, the same topping twice, and a multiplying decorator whose position changes the bill. |
| `Middleware/SubclassChainTests.cs` | 5 | The combination class works; the supplier is the top of the hierarchy, so a `sealed` class cannot take its place; copy-paste and flags hold a field, so both work on it; the `flags` and `subclasses` runs print 32 and 325, counted from the five boolean parameters. |
| `Middleware/ClassicDecoratorTests.cs` | 12 | Each decorator on its own, the cache's time limit at the boundary, ordering, decoration over a `sealed` class, and GoF consequence 3 (a decorator and its component aren't identical). |
| `Middleware/VariationsTests.cs` | 5 | Classic, fluent and functional assembly produce identical behavior and identical numbers; the caching middleware's time limit at the boundary. |
| `Gof/Visual/DesignComparisonTests.cs` | 6 | Subclassing and decorating draw the same picture; the difference is what a third embellishment costs, counted from the namespaces; the `gof-visual-problem` run's counts. |
| `Gof/Visual/SkinAndGutsTests.cs` | 5 | A style is a separate hierarchy, so a fourth style leaves the decorator untouched. |
| `Gof/Stream/StreamTests.cs` | 8 | Transformations against destinations, added instead of multiplied, and `Close` reaching all the way down; the counts the `gof-stream-problem` and `gof-stream` runs print; `CompressingSocketStream` repeats the body of `CompressingFileStream`. |
| `Hw/FeeEngineTests.cs` | 5 | Subtraction versus multiplication, and why one of them makes position matter; on a 0.05 basket, rounding at each step gives 0.06 and 0.05 for the two discount orders. |
| `Hw/InvoicePipelineTests.cs` | 5 | Round-trips, ordering against compressibility, and a wrong chain refused rather than silently wrong. |
| `Hw/PowerUpsTests.cs` | 6 | Stacking, expiry, revocation, and a decorator that forwards zero times. |
| `Io/InvoiceStreamTests.cs` | 3 | One more decorator, a smaller file, and the same total read back. The plain file is 274 bytes. The gzipped file is 194 bytes, and the same bytes in one write at the smallest size are 186. |
| `SlideRunsTests.cs` | 15 | Each runner entry a slide names: it returns normally and prints the lines the slide quotes. |

## Two things worth knowing before changing them

**Time is injected, never read.** Nothing calls `DateTime.Now`; the decorators that care
about time take an `IClock`, and the tests hand them a `ManualClock`. It moves when
`SimulatedRemotePriceFeed` charges a call its latency, and when a test advances it by hand.

**The cache's time limit is tested at the boundary.** The classic `CachingPriceFeed` and the
functional `Caching` middleware each get a call one tick before the time limit (a hit, the
supplier is not called again) and a call exactly at the limit (a miss). Changing `<` to `<=`
in either comparison fails exactly one test. The rate-limit window is still not tested past
its end.

**Failures are scripted, not random.** `SimulatedRemotePriceFeed.FailNext(n)` queues
outages that the next calls will hit, so "retrying forwards three times and then succeeds"
is a fact about the test rather than a hope about the network.

## Run it with

```bash
cd "~/Development/NET/Design Patterns/Design Patterns with CSharp/Decorator"

# all 82
~/.dotnet/dotnet test tests/Decorator.Tests

# one file's worth
~/.dotnet/dotnet test tests/Decorator.Tests --filter "FullyQualifiedName~ToastTests"

# one test
~/.dotnet/dotnet test tests/Decorator.Tests --filter "FullyQualifiedName~TheSameToppingTwice"

# with each test's name printed
~/.dotnet/dotnet test tests/Decorator.Tests -v normal
```

The `dotnet` on `PATH` will not do: a tracked `global.json` at the repository root pins the
SDK to 10.0.0, and the PATH SDK reports that as "The command could not be loaded".
