{
  description = "Wolverine Integration Tests";
  inputs = {
    nixpkgs.url = "github:nixos/nixpkgs?ref=nixos-unstable";
  };
  outputs =
    {
      self,
      nixpkgs,
    }:
    let
      system = "x86_64-linux";
      pkgs = import nixpkgs { inherit system; };
      dotnetPkg = (
        with pkgs.dotnetCorePackages;
        combinePackages [
          sdk_10_0
        ]
      );
      ldLibPath = builtins.getEnv "LD_LIBRARY_PATH";
    in
    {
      devShells.${system}.default = pkgs.mkShellNoCC {
        packages =
          (with pkgs; [
            nodejs_20
            jre17_minimal
          ])
          ++ [ dotnetPkg ];

        DOTNET_ROOT = "${dotnetPkg}/share/dotnet";
        JAVA_HOME = "${pkgs.jre17_minimal}";
        LD_LIBRARY_PATH = "${pkgs.icu}/lib:${pkgs.stdenv.cc.cc.lib}/lib:${ldLibPath}";
      };
    };
}
