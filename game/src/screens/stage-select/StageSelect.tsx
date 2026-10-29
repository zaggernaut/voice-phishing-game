import imgEnvironmentSharedPlate from "../../assets/figma/room.png"
import type { Screen } from "../../state/screens"

export default function StageSelect({ navigate }: { navigate: (screen: Screen) => void }) {
  return (
    <div className="f0 f1 f2" data-node-id="2:83" data-name="02 / 스테이지 선택">
      <div className="f3 f4 f5 f6 f7" data-node-id="2:84" data-name="Environment / shared plate">
        <img alt="" className="f3 f8 f9 f10 f11 f2" src={imgEnvironmentSharedPlate} />
      </div>
      <div className="f3 f12 f4 f5 f6 f7" data-node-id="32:855" data-name="Readability scrim" />
      <p className="f13 f3 f14 f15 f16 f55 f22 f56 f57 f21" data-node-id="32:875">
        어떤 하루를 만나볼까요?
      </p>
      <p className="f13 f3 f14 f15 f16 f58 f59 f60 f61 f21" data-node-id="32:876">
        일상 속 에피소드
      </p>
      <div className="f3 f62 f63 f55 f64 f65 f66" data-node-id="32:877" data-name="Episode 1" />
      <div className="f3 f67 f68 f69 f70" data-node-id="32:878" data-name="Episode thumbnail 1">
        <img alt="" className="f3 f8 f9 f10 f11 f2" src={imgEnvironmentSharedPlate} />
      </div>
      <p className="f13 f3 f14 f15 f16 f71 f72 f73 f74 f21" data-node-id="32:879">
        STAGE 01
      </p>
      <p className="f13 f3 f14 f15 f16 f71 f22 f75 f76 f21" data-node-id="32:880">
        평범한 오후
      </p>
      <p className="f13 f3 f14 f15 f16 f71 f77 f73 f78 f21" data-node-id="32:881">
        플레이 가능 · 아직 플레이하지 않음
      </p>
      <button onClick={() => navigate("quest-intro")} type="button" className="f3 f32 f33 f34 f35 f36 f37 f38 f71 f39 f40 f41 f42 f79 f80" data-node-id="32:882" data-name="Button / 에피소드 선택">
        <p className="f13 f14 f15 f16 f1 f45 f46 f47 f48 f21" data-node-id="32:883">
          에피소드 선택
        </p>
      </button>
      <div className="f3 f62 f63 f81 f64 f65 f66" data-node-id="32:885" data-name="Episode 2" />
      <div className="f3 f67 f82 f69 f70" data-node-id="32:886" data-name="Episode thumbnail 2 / 제작 예정 이미지">
        <img alt="" className="f3 f8 f9 f10 f11 f2" src={imgEnvironmentSharedPlate} />
      </div>
      <div className="f3 f83 f67 f82 f84 f69 f70" data-node-id="32:887" data-name="Thumbnail pending" />
      <p className="f13 f3 f14 f15 f16 f85 f86 f87 f88 f21" data-node-id="32:888">
        이미지 제작 예정
      </p>
      <p className="f13 f3 f14 f15 f16 f89 f72 f73 f74 f21" data-node-id="32:889">
        STAGE 02
      </p>
      <p className="f13 f3 f14 f15 f16 f89 f22 f75 f76 f21" data-node-id="32:890">
        기다리던 택배
      </p>
      <p className="f13 f3 f14 f15 f16 f89 f90 f73 f78 f21" data-node-id="32:891">
        추후 개발 예정
      </p>
      <button disabled className="f3 f49 f33 f35 f36 f37 f38 f89 f39 f40 f41 f42 f79 f80" data-node-id="32:892" data-name="Button / 개발 예정 / disabled">
        <p className="f13 f14 f15 f16 f1 f45 f51 f47 f21" data-node-id="32:893">
          개발 예정
        </p>
      </button>
      <div className="f3 f62 f63 f91 f64 f65 f66" data-node-id="32:894" data-name="Episode 3" />
      <div className="f3 f67 f92 f69 f70" data-node-id="32:895" data-name="Episode thumbnail 3 / 제작 예정 이미지">
        <img alt="" className="f3 f8 f9 f10 f11 f2" src={imgEnvironmentSharedPlate} />
      </div>
      <div className="f3 f83 f67 f92 f84 f69 f70" data-node-id="32:896" data-name="Thumbnail pending" />
      <p className="f13 f3 f14 f15 f16 f93 f86 f87 f88 f21" data-node-id="32:897">
        이미지 제작 예정
      </p>
      <p className="f13 f3 f14 f15 f16 f94 f72 f73 f74 f21" data-node-id="32:898">
        STAGE 03
      </p>
      <p className="f13 f3 f14 f15 f16 f94 f22 f75 f76 f21" data-node-id="32:899">
        가족의 연락
      </p>
      <p className="f13 f3 f14 f15 f16 f94 f90 f73 f78 f21" data-node-id="32:900">
        추후 개발 예정
      </p>
      <button disabled className="f3 f49 f33 f35 f36 f37 f38 f94 f39 f40 f41 f42 f79 f80" data-node-id="32:901" data-name="Button / 개발 예정 / disabled">
        <p className="f13 f14 f15 f16 f1 f45 f51 f47 f21" data-node-id="32:902">
          개발 예정
        </p>
      </button>
      <div className="f3 f62 f63 f95 f64 f65 f66" data-node-id="32:903" data-name="Episode 4" />
      <div className="f3 f67 f96 f69 f70" data-node-id="32:904" data-name="Episode thumbnail 4 / 제작 예정 이미지">
        <img alt="" className="f3 f8 f9 f10 f11 f2" src={imgEnvironmentSharedPlate} />
      </div>
      <div className="f3 f83 f67 f96 f84 f69 f70" data-node-id="32:905" data-name="Thumbnail pending" />
      <p className="f13 f3 f14 f15 f16 f97 f86 f87 f88 f21" data-node-id="32:906">
        이미지 제작 예정
      </p>
      <p className="f13 f3 f14 f15 f16 f98 f72 f73 f74 f21" data-node-id="32:907">
        STAGE 04
      </p>
      <p className="f13 f3 f14 f15 f16 f98 f22 f75 f76 f21" data-node-id="32:908">
        혼자 있는 날
      </p>
      <p className="f13 f3 f14 f15 f16 f98 f90 f73 f78 f21" data-node-id="32:909">
        추후 개발 예정
      </p>
      <button disabled className="f3 f49 f33 f35 f36 f37 f38 f98 f39 f40 f41 f42 f79 f80" data-node-id="32:910" data-name="Button / 개발 예정 / disabled">
        <p className="f13 f14 f15 f16 f1 f45 f51 f47 f21" data-node-id="32:911">
          개발 예정
        </p>
      </button>
      <button onClick={() => navigate("main-menu")} type="button" className="f3 f52 f33 f34 f35 f36 f37 f38 f55 f39 f40 f41 f42 f99 f100" data-node-id="32:912" data-name="Button / 메인 메뉴">
        <p className="f13 f14 f15 f16 f1 f45 f22 f47 f48 f21" data-node-id="32:913">
          메인 메뉴
        </p>
      </button>
    </div>
  );
}