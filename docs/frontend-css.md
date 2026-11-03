# Bootstrap CSS

The shared layouts use `wwwroot/css/bootstrap.min.css`, generated from the
vendored Bootstrap stylesheet. Only selectors referenced in Razor views and
JavaScript are retained, including responsive utilities. The generated file is
committed and published with the app; Node is not required on the web server.

After adding Bootstrap classes, run from the repository root (Node 20 or 22+):

```powershell
./tools/build-bootstrap.ps1
```

Keep runtime interaction classes in the script's safelist. If code constructs a
Bootstrap class from fragments, add the complete class to that safelist too.
Check both mobile and desktop layouts after regenerating.

The main layout queues Google Analytics immediately but downloads its script
after the page load event, during idle time. It should not compete with the
stylesheets and logo during the first render.
